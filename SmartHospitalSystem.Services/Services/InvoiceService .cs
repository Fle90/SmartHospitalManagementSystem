using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SmartHospitalSystem.Services.Services
{
    public class InvoiceService: IInvoiceService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IRepository<Prescription> presRepo;
        private readonly IRepository<Doctor> doctorRepo;
        private readonly IRepository<Patient> patientRepo;
        private readonly IRepository<DrugCatalog> drugCatalogRepo;
        private readonly IRepository<Appointment> appointmentRepo;
        private readonly IRepository<Invoice> invoiceRepo;
        private readonly IRepository<TestCatalog> testCatalogRepo;
        private readonly IRepository<PatientInsurance> patientInsuranceRepo;

        public InvoiceService(UserManager<ApplicationUser> userManager,IRepository<Prescription> presRepo,IRepository<Doctor> DoctorRepo,IRepository<Patient> PatientRepo,IRepository<DrugCatalog> drugCatalogRepo,IRepository<Appointment> AppointmentRepo,IRepository<Invoice> InvoiceRepo,IRepository<TestCatalog> testCatalogRepo,IRepository<PatientInsurance> PatientInsuranceRepo)
        {
            this.userManager = userManager;
            this.presRepo = presRepo;
            doctorRepo = DoctorRepo;
            patientRepo = PatientRepo;
            this.drugCatalogRepo = drugCatalogRepo;
            appointmentRepo = AppointmentRepo;
            invoiceRepo = InvoiceRepo;
            this.testCatalogRepo = testCatalogRepo;
            patientInsuranceRepo = PatientInsuranceRepo;
        }

        public async Task<InvoiceDto> CreateInvoiceForAppointmentAsync(int appointmentId)
        {
            var appointment = await appointmentRepo.GetByIdAsync(
                A => A.Id == appointmentId,
                q => q.Include(A=> A.Patient)
                );



            if (appointment == null)
                throw new KeyNotFoundException("Appointment Not Found");

            var existingInvoice = await invoiceRepo.GetByIdAsync(
                i => i.AppointmentId == appointmentId);

            if (existingInvoice != null)
                throw new InvalidOperationException("Invoice already exists for this appointment");

            var invoice = new Invoice
            {
                PatientId = appointment.PatientId,
                AppointmentId = appointmentId,
                InvoiceStatus = InvoiceStatus.Draft,
                Items = new List<InvoiceItem>()
            };
            var doctor = await doctorRepo.GetByIdAsync(d => d.Id == appointment.DoctorId);
            var patientInsurance = await patientInsuranceRepo.GetByIdAsync(
                i => i.PatientId == appointment.PatientId
                     && DateTime.UtcNow >= i.StartDate
                     && DateTime.UtcNow <= i.EndDate,
                q => q.Include(i => i.InsurancePlan)
            );
            decimal coveragePercent = 0;
            if (patientInsurance != null && !string.IsNullOrWhiteSpace(patientInsurance.InsurancePlan.CoverageRulesJson))
            {
                JsonElement obj = JsonSerializer.Deserialize<JsonElement>(patientInsurance.InsurancePlan.CoverageRulesJson);
                coveragePercent = GetCoveragePercent(obj, "appointment");
            }

            decimal subtotal = appointment.Price;
            decimal insuranceAmount = subtotal * coveragePercent;
            decimal patientAmount = subtotal - insuranceAmount;

            var appointmentItem = new InvoiceItem
            {
                ItemType = InvoiceItemType.Appointment,
                ItemName = $"Appointment with Dr. {doctor.FirstName} {doctor.LastName}",
                UnitPrice = appointment.Price,
                Quantity = 1,
                Subtotal = subtotal,
                InsurancePercentage = coveragePercent,
                InsuranceAmount = insuranceAmount,
                PatientAmount = patientAmount
            };

            invoice.Items.Add(appointmentItem);

            invoice.TotalAmount = subtotal;
            invoice.InsuranceCoveredAmount = insuranceAmount;
            invoice.AmountToPay = patientAmount;

            await invoiceRepo.AddAsync(invoice);
            await invoiceRepo.SaveAsync();

            return MapInvoiceToDto(invoice);
        }

        public async Task<InvoiceItemDto> AddLabTestToInvoiceAsync(int appointmentId, int labTestId,int orderId)
        {
           
            var openInvoice = await invoiceRepo.GetByIdAsync(
                i => i.AppointmentId == appointmentId && i.InvoiceStatus != InvoiceStatus.Paid,
                q => q.Include(i => i.Items).Include(i => i.Patient).ThenInclude(p => p.patientInsurance)
            );
            if (openInvoice == null)
            {
                var appointment = await appointmentRepo.GetByIdAsync(a => a.Id == appointmentId);
                openInvoice = new Invoice
                {
                    AppointmentId = appointmentId,
                    PatientId = appointment.PatientId, 
                    InvoiceStatus = InvoiceStatus.Draft,
                    Items = new List<InvoiceItem>(),
                };
                await invoiceRepo.AddAsync(openInvoice);
                await invoiceRepo.SaveAsync();
            }

            var labTest = await testCatalogRepo.GetByIdAsync(t=> t.Id == labTestId);

            if (labTest == null) throw new KeyNotFoundException("Test Not Found");


            decimal insurancePercentage = 0;
            var patientInsurance = await patientInsuranceRepo.GetByIdAsync(
                p => p.PatientId == openInvoice.PatientId 
                     && p.StartDate <= DateTime.UtcNow 
                     && p.EndDate >= DateTime.UtcNow,
                q => q.Include(pi => pi.InsurancePlan)

                );

            if (patientInsurance != null &&
                !string.IsNullOrWhiteSpace(patientInsurance.InsurancePlan.CoverageRulesJson))
            {
                JsonElement rules =
                    JsonSerializer.Deserialize<JsonElement>(
                        patientInsurance.InsurancePlan.CoverageRulesJson);

                insurancePercentage = GetCoveragePercent(rules, "labTests");
            }
            decimal subtotal = labTest.Price;
            var item = new InvoiceItem
            {
                ItemType = InvoiceItemType.LabTest,
                ItemName = labTest.Name,
                UnitPrice = labTest.Price,
                Quantity = 1,
                Subtotal = subtotal,
                InsurancePercentage = insurancePercentage,
                InsuranceAmount = subtotal * insurancePercentage,
                PatientAmount = subtotal - (subtotal * insurancePercentage),
                TestOrderId = orderId
            };

            openInvoice.Items.Add(item);
            openInvoice.TotalAmount += item.Subtotal;
            openInvoice.InsuranceCoveredAmount += item.InsuranceAmount;
            openInvoice.AmountToPay = openInvoice.TotalAmount - openInvoice.InsuranceCoveredAmount;

            await invoiceRepo.SaveAsync();
            return MapInvoiceItemToDto(item);
        }

        public async Task<InvoiceItemDto> AddDrugToInvoiceAsync(int appointmentId, int drugId, int quantity)
        {
            if (quantity <= 0)
                throw new ValidationException("Quantity must be greater than zero");


            var openInvoice = await invoiceRepo.GetByIdAsync(
                i => i.AppointmentId == appointmentId && i.InvoiceStatus != InvoiceStatus.Paid,
                q => q.Include(i => i.Items).Include(i => i.Patient).ThenInclude(p => p.patientInsurance)
            );
            if (openInvoice == null)
            {
                var appointment = await appointmentRepo.GetByIdAsync(a => a.Id == appointmentId);
                if (appointment == null) throw new KeyNotFoundException("Appointment not found to attach invoice");

                openInvoice = new Invoice
                {
                    AppointmentId = appointmentId,
                    PatientId = appointment.PatientId,
                    InvoiceStatus = InvoiceStatus.Draft, 
                    Items = new List<InvoiceItem>()
                };
                await invoiceRepo.AddAsync(openInvoice);
                await invoiceRepo.SaveAsync();
            }

            var drug = await drugCatalogRepo.GetByIdAsync(d => d.Id == drugId);

            if (drug == null) throw new KeyNotFoundException("Drug Not Found");
            if (drug.StockQuantity < quantity)
                throw new InvalidOperationException($"Insufficient stock for {drug.TradeName}");

            decimal insurancePercentage = 0;
            var patientInsurance = await patientInsuranceRepo.GetByIdAsync(
                pi=> pi.PatientId == openInvoice.PatientId
                     && pi.StartDate <= DateTime.UtcNow
                     && pi.EndDate >= DateTime.UtcNow,
                    q=> q.Include(pi => pi.InsurancePlan)

                );

            if (patientInsurance != null &&
                !string.IsNullOrWhiteSpace(patientInsurance.InsurancePlan.CoverageRulesJson))
            {
                JsonElement rules =
                    JsonSerializer.Deserialize<JsonElement>(
                        patientInsurance.InsurancePlan.CoverageRulesJson);

                insurancePercentage = GetCoveragePercent(rules, "medication");
            }
            decimal subtotal = drug.Price * quantity;

            var item = new InvoiceItem
            {
                ItemType = InvoiceItemType.Drug,
                ItemName = drug.TradeName,
                UnitPrice = drug.Price,
                Quantity = quantity,
                Subtotal = subtotal,
                InsurancePercentage = insurancePercentage,
                InsuranceAmount = subtotal * insurancePercentage,
                PatientAmount = subtotal - (subtotal * insurancePercentage)
            };

            openInvoice.Items.Add(item);
            openInvoice.TotalAmount += subtotal;
            openInvoice.InsuranceCoveredAmount += item.InsuranceAmount;
            openInvoice.AmountToPay = openInvoice.TotalAmount - openInvoice.InsuranceCoveredAmount;

            await invoiceRepo.SaveAsync();
            return MapInvoiceItemToDto(item);
        }

        public async Task<InvoiceDto> GetInvoiceByIdAsync(int invoiceId, string userId, bool isPatient)
        {
            var invoice = await invoiceRepo.GetByIdAsync(
                i=> i.Id == invoiceId,
                q=> q.Include(i => i.Items).Include(i => i.Patient)
                );

            if (invoice == null) throw new KeyNotFoundException("Invoice Not Found");
            if (isPatient && invoice.Patient?.UserId != userId)
                throw new UnauthorizedAccessException("You are not allowed to view this invoice.");

            return MapInvoiceToDto(invoice);
        }

        public async Task<PaginationResult<InvoiceDto>> GetInvoicesByPatientIdAsync(string userId, PaginationParams? paginationParams)
        {
            var user = await userManager.Users
                .Include(u => u.PatientProfile)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) throw new KeyNotFoundException("Patient Not Found");
            if (user.PatientProfile == null) throw new KeyNotFoundException("Patient Not Found");
            var invoices = await invoiceRepo.GetAllAsync(
                i => i.PatientId == user.PatientProfile.Id,
                paginationParams,
                q => q.Include(i => i.Items),
                orderBy: A => A.OrderByDescending(a => a.Id)
                );
            var paginationResult = new PaginationResult<InvoiceDto>
            {
                Data = invoices.Data.Select(MapInvoiceToDto).ToList(),
                TotalCount = invoices.TotalCount,
                PageNumber =invoices.PageNumber,
                PageSize = invoices.PageSize
            };
            return paginationResult;
        }

        private InvoiceDto MapInvoiceToDto(Invoice invoice)
        {
            return new InvoiceDto
            {
                Id = invoice.Id,
                PatientId = invoice.PatientId,
                TotalAmount = invoice.TotalAmount,
                InsuranceCoveredAmount = invoice.InsuranceCoveredAmount,
                AmountToPay = invoice.AmountToPay,
                InvoiceStatus = invoice.InvoiceStatus,
                Items = invoice.Items.Select(MapInvoiceItemToDto).ToList()
            };
        }

        private InvoiceItemDto MapInvoiceItemToDto(InvoiceItem item)
        {
            return new InvoiceItemDto
            {
                Id = item.Id,
                ItemType = item.ItemType,
                ItemName = item.ItemName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                Subtotal = item.Subtotal,
                InsuranceAmount = item.InsuranceAmount,
                PatientAmount = item.PatientAmount
            };
        }

        public async Task<decimal> CalculateInvoiceTotalAsync(int invoiceId)
        {
            var invoice = await invoiceRepo.GetByIdAsync(
                i=> i.Id == invoiceId,
                q=> q.Include(i => i.Items)
                );

            if (invoice == null) throw new KeyNotFoundException("Invoice Not Found");

            invoice.TotalAmount = invoice.Items.Sum(i => i.Subtotal);
            invoice.InsuranceCoveredAmount = invoice.Items.Sum(i => i.InsuranceAmount);
            invoice.AmountToPay = invoice.TotalAmount - invoice.InsuranceCoveredAmount;

            await invoiceRepo.SaveAsync();
            return invoice.AmountToPay;
        }

        private decimal GetCoveragePercent(JsonElement root, string section)
        {
            if (root.ValueKind == JsonValueKind.Undefined)
                return 0m;

            if (root.TryGetProperty(section, out var sec) &&
                sec.TryGetProperty("coveragePercent", out var percent))
            {
                return percent.GetDecimal();
            }

            return 0m;
        }

        public async Task<PaginationResult<InvoiceDto>> GetAllInvoicesAsync(PaginationParams? paginationParams)
        {
            var result = await invoiceRepo.GetAllAsync(
                paginationParams: paginationParams,
                includeFunc: q => q.Include(i => i.Items),
                orderBy: A => A.OrderByDescending(a => a.Id)
            );
            var paginationResult = new PaginationResult<InvoiceDto>
            {
                Data = result.Data.Select(MapInvoiceToDto).ToList(),
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };
            return paginationResult;
        }
    }
}

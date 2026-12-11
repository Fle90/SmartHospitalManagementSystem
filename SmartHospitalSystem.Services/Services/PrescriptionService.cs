using AutoMapper;
using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Core.Models.Enums;
using SmartHospitalSystem.Infrastructure.ApplicationDbContext;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Text;

namespace SmartHospitalSystem.Services.Services
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly IInvoiceService invoiceService;
        private readonly IRepository<Invoice> invoiceRepoo;
        private readonly IRepository<Patient> patientRepo;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly HospitalDbContext context;
        private readonly IMapper maaper;
        private readonly IRepository<DrugCatalog> drugRepo;
        private readonly IRepository<Prescription> prescriptionRepo;
        private readonly IRepository<PrescriptionItem> preItemRepo;
        private readonly IRepository<Appointment> apprepo;
        private readonly INotificationService notificationService;
        public PrescriptionService(INotificationService notificationService,IRepository<Appointment> apprepo,IInvoiceService invoiceService,IRepository<Invoice> invoiceRepoo,IRepository<Patient> patientRepo,UserManager<ApplicationUser> userManager,HospitalDbContext context,IMapper maaper,IRepository<DrugCatalog> drugRepo ,IRepository<Prescription> PrescriptionRepo,IRepository<PrescriptionItem> preItemRepo)
        {
            this.notificationService = notificationService;
            this.invoiceService = invoiceService;
            this.invoiceRepoo = invoiceRepoo;
            this.patientRepo = patientRepo;
            this.userManager = userManager;
            this.context = context;
            this.maaper = maaper;
            this.drugRepo = drugRepo;
            prescriptionRepo = PrescriptionRepo;
            this.preItemRepo = preItemRepo;
            this.apprepo = apprepo;
        }
        public async Task<PrescriptionDto> CreatePrescriptionAsync(PrescriptionRequestDto prescriptionRequest,string userId)
        {

            if (!prescriptionRequest.PrescriptionItems.Any())
                throw new ValidationException("Prescription must contain at least one drug");

            var user = await userManager.Users.Include(U=>U.DoctorProfile).FirstOrDefaultAsync(U => U.Id == userId);
            if (user == null || user?.DoctorProfile == null) throw new KeyNotFoundException("User not found");
            var doctorID = user.DoctorProfile.Id;

            var drugIds = prescriptionRequest.PrescriptionItems.Select(d => d.DrugCatalogId).Distinct();
            var validDrugsCount = await drugRepo.CountAsync(d => drugIds.Contains(d.Id));
            if (validDrugsCount != drugIds.Count())
                throw new ValidationException("One or more drugs are invalid");
            var app = await apprepo.GetByIdAsync(a => a.Id == prescriptionRequest.AppointmentId,
                   q => q.Include(a => a.Patient).Include(a => a.Doctor)
            );
            if(app == null) throw new KeyNotFoundException("Appointment Not Found");
            if(app.DoctorId != doctorID) throw new UnauthorizedAccessException("You are not authorized to create a prescription for this appointment");
            var patient = await patientRepo.GetByIdAsync(p => p.Id == app.PatientId);
            if (patient == null) throw new KeyNotFoundException("Patient Not Found");

            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var prescription = new Prescription()
                {
                    PatientId = patient.Id,
                    DoctorId = doctorID,
                    DateIssued = DateTime.UtcNow,
                    Status = PrescriptionStatus.PendingPayment,
                    AppointmentId = prescriptionRequest.AppointmentId
                };

                await prescriptionRepo.AddAsync(prescription);
                await prescriptionRepo.SaveAsync();

                var prescriptionItems = new List<PrescriptionItem>();

                foreach (var itemDto in prescriptionRequest.PrescriptionItems)
                {
                    
                    var pItem = new PrescriptionItem
                    {
                        PrescriptionId = prescription.Id,
                        DrugCatalogId = itemDto.DrugCatalogId,
                        Quantity = itemDto.Quantity,       
                        Instructions = itemDto.Instructions 
                    };
                    prescriptionItems.Add(pItem);

                    
                    if (prescriptionRequest.AppointmentId > 0)
                    {
                        
                        await invoiceService.AddDrugToInvoiceAsync(
                            prescriptionRequest.AppointmentId,
                            itemDto.DrugCatalogId,
                            itemDto.Quantity
                        );
                    }
                }
                await preItemRepo.AddRangeAsync(prescriptionItems);
                await preItemRepo.SaveAsync();
                var p = await prescriptionRepo.GetByIdAsync(p => p.Id == prescription.Id, q => q.Include(p => p.Doctor).Include(p => p.Patient).Include(p => p.PrescriptionItems));
                var presDto = maaper.Map<PrescriptionDto>(p);
                await transaction.CommitAsync();
                var patientUser = await userManager.Users.Include(U => U.PatientProfile).FirstOrDefaultAsync(U => U.PatientProfile.Id == p.PatientId);
                if (patientUser != null)
                {
                    await notificationService.SendNotificationAsync(
                        userId: patientUser.Id,
                        title: "روشتة طبية جديدة",
                        message: "قام الطبيب بإصدار روشتة طبية جديدة لك.",
                        type: "Prescription",
                        relatedId: prescription.Id,
                        relatedType: "Prescription"
                    );
                }
                return presDto;
                
            }
            catch
            {
                transaction.Rollback(); 
                throw;
            }
        }

        public async Task<PaginationResult<DrugCatalogDto>> GetDrugCatalogAsync(PaginationParams? paginationParams)
        {
            var drugsCatalog = await drugRepo.GetAllAsync(paginationParams:paginationParams);
            return new PaginationResult<DrugCatalogDto>
            {
                Data = maaper.Map<IEnumerable<DrugCatalogDto>>(drugsCatalog.Data),
                TotalCount = drugsCatalog.TotalCount,
                PageNumber = drugsCatalog.PageNumber,
                PageSize = drugsCatalog.PageSize
            };
            
        }

        public async Task AddDrug(DrugCatalogDto drug)
        {
            var d = maaper.Map<DrugCatalog>(drug);
            await drugRepo.AddAsync(d);
            await drugRepo.SaveAsync();
        }

        public async Task<PaginationResult<PrescriptionDto>> GetPatientPrescriptionsAsync(string userId , PaginationParams? paginationParams)
        {
            var usr = await userManager.Users.Include(u => u.PatientProfile).FirstOrDefaultAsync(u => u.Id == userId);
            if(usr == null || usr?.PatientProfile == null) throw new KeyNotFoundException("User not found");



            var prescriptions =  await prescriptionRepo.GetAllAsync(
                p => p.PatientId == usr.PatientProfile.Id,
                paginationParams,
                q=> q.Include(p => p.Doctor).Include(p => p.Patient).Include(p => p.PrescriptionItems),
                orderBy: A => A.OrderByDescending(a => a.Id)
                );



            return new PaginationResult<PrescriptionDto>
            {
                Data = maaper.Map<IEnumerable<PrescriptionDto>>(prescriptions.Data),
                TotalCount = prescriptions.TotalCount,
                PageNumber = prescriptions.PageNumber,
                PageSize = prescriptions.PageSize
            };
        }

        public async Task<PrescriptionDto> GetPrescriptionDetailsIdAsync(int prescriptionId, string userId, bool isPatient)
        {
            var prescription= await prescriptionRepo.GetByIdAsync(
                p => p.Id == prescriptionId,
                q => q.Include(p => p.Doctor).Include(p => p.Patient).Include(p => p.PrescriptionItems)
                );
            if (prescription == null)
                throw new KeyNotFoundException("Prescription not found");
            if (isPatient && prescription.Patient?.UserId != userId)
                throw new UnauthorizedAccessException("You are not allowed to view this prescription.");
            return maaper.Map<PrescriptionDto>(prescription);
        }

        public async Task DispensedDrugAsync(int prescriptionId, int DugId, int Quantity)
        {
            if (Quantity <= 0)
                throw new ValidationException("Quantity must be greater than zero");
            var prescription = await prescriptionRepo.GetByIdAsync(p => p.Id == prescriptionId, q => q.Include(p => p.PrescriptionItems));
            if (prescription == null)
                throw new KeyNotFoundException("Prescription not found");
            if (prescription.Status == PrescriptionStatus.PendingPayment || prescription.Status == PrescriptionStatus.Cancelled)
                throw new InvalidOperationException("Prescription is not ready to be dispensed");
            if (!prescription.PrescriptionItems.Any(i => i.DrugCatalogId == DugId && Quantity <= i.Quantity))
                throw new ValidationException("Drug or quantity does not match the prescription");
            var drug = await drugRepo.GetByIdAsync(d => d.Id == DugId);
            if (drug == null)
                throw new KeyNotFoundException("Drug not found");
            if (drug.StockQuantity < Quantity)
                throw new ValidationException("Insufficient stock for the requested drug");
            drug.StockQuantity -= Quantity;
            prescription.Status = PrescriptionStatus.Dispensed;
            await prescriptionRepo.SaveAsync();
            await drugRepo.SaveAsync();
        }

        public async Task UpdateStokeQ(int drugId, int quantity)
        {
            if (quantity < 0)
                throw new ValidationException("Stock quantity cannot be negative");
            var drug = await drugRepo.GetByIdAsync(d => d.Id == drugId);
            if (drug == null)
                throw new KeyNotFoundException("Drug not found");
            drug.StockQuantity = quantity;
            await drugRepo.SaveAsync();
        }

        public async Task<DrugCatalogDto> GetDrugDetailes(int drugId)
        {
            var drug = await drugRepo.GetByIdAsync(a => a.Id == drugId );
            if (drug == null)
                throw new KeyNotFoundException("Drug not found");
            return maaper.Map<DrugCatalogDto>(drug);

        }

        public  async Task<PaginationResult<PrescriptionDto>> GetAllPrescriptionsAsync(bool isManager,PaginationParams? paginationParams)
        {
            var prescriptions = await prescriptionRepo.GetAllAsync( p => p.Status == PrescriptionStatus.ReadyToDispense,
                paginationParams,
                q => q.Include(p => p.Doctor).Include(p => p.Patient).Include(p => p.PrescriptionItems),
                orderBy: A => A.OrderByDescending(a => a.Id)
                );
            if (isManager) 
            {
                prescriptions = await prescriptionRepo.GetAllAsync(
                    paginationParams: paginationParams,
                    includeFunc: q => q.Include(p => p.Doctor).Include(p => p.Patient).Include(p => p.PrescriptionItems),
                    orderBy: A => A.OrderByDescending(a => a.Id)
                );
            }
            return new PaginationResult<PrescriptionDto> 
            {
                Data = maaper.Map<IEnumerable<PrescriptionDto>>(prescriptions.Data),
                TotalCount = prescriptions.TotalCount,
                PageNumber = prescriptions.PageNumber,
                PageSize = prescriptions.PageSize
            };
        }
    }
}

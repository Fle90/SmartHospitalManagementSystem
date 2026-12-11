using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Core.Models.Enums;
using SmartHospitalSystem.Infrastructure.ApplicationDbContext;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartHospitalSystem.Services.Services
{
    public class PaymentService: IPaymentService
    {
        private readonly IRepository<Prescription> prescriptionRepo;
        private readonly IRepository<TestOrder> orderRepo;
        private readonly HospitalDbContext context;
        private readonly IRepository<BankCard> bankCardRepo;
        private readonly IRepository<Invoice> invoiceRepo;
        private readonly IRepository<Payment> paymentRepo;

        public PaymentService(IRepository<Prescription> prescriptionRepo, IRepository<TestOrder> orderRepo,HospitalDbContext context,IRepository<BankCard> bankCardRepo, IRepository<Invoice> InvoiceRepo, IRepository<Payment> PaymentRepo)
        {
            this.prescriptionRepo = prescriptionRepo;
            this.orderRepo = orderRepo;
            this.context = context;
            this.bankCardRepo = bankCardRepo;
            invoiceRepo = InvoiceRepo;
            paymentRepo = PaymentRepo;
        }

        public async Task<PaymentDto> PayInvoiceAsync(CreatePaymentDto paymentDto, string userId)
        {   

            var invoice = await invoiceRepo.GetByIdAsync(
                i=> i.Id == paymentDto.InvoiceId,
                q => q.Include(i => i.Items).ThenInclude(i => i.TestOrder)
                .Include(i=> i.Appointment)
                .Include(i => i.Patient)
                );


            if (invoice == null) throw new KeyNotFoundException("invoice not found");
            if (invoice.Patient?.UserId != userId)
                throw new UnauthorizedAccessException("You are not allowed to pay this invoice.");
            if (invoice.InvoiceStatus == InvoiceStatus.Paid) throw new InvalidOperationException("Invoice fully paid and closed");

            BankCard customerCard = null;
            BankCard hospitalCard = await bankCardRepo.GetByIdAsync(hc => hc.HolderName == "HOSPITAL_MAIN_ACCOUNT");
            if (hospitalCard == null)
                throw new InvalidOperationException("Hospital bank account not configured");

            using var trans = context.Database.BeginTransaction();
            try
            {
                if (paymentDto.PaymentMethod == PaymentMethod.CreditCard)
                {
                    customerCard = await bankCardRepo.GetByIdAsync(c => c.Id == paymentDto.BankCardId);

                    if (customerCard == null)
                        throw new ValidationException("BankCard not found.");

                    if (!customerCard.IsActive)
                        throw new ValidationException("BankCard is inactive.");

                    if (customerCard.ExpiryDate < DateTime.UtcNow)
                        throw new ValidationException("BankCard has expired.");

                    if (customerCard.Balance < invoice.AmountToPay)
                        throw new InvalidOperationException("Insufficient balance.");


                    customerCard.Balance -= invoice.AmountToPay;
                    hospitalCard.Balance += invoice.AmountToPay;
                    await bankCardRepo.SaveAsync();
                }

                var payment = new Payment
                {
                    InvoiceId = invoice.Id,
                    PaidAmount = invoice.AmountToPay,
                    RemainingAmount = 0,
                    PaymentMethod = paymentDto.PaymentMethod,
                    PaymentStatus = PaymentStatus.Success,
                    TransactionNumber = Guid.NewGuid().ToString(),
                    PaymentDate = DateTime.UtcNow,
                    BankCardId = customerCard?.Id,
                    Notes = paymentDto.Notes
                };
                await paymentRepo.AddAsync(payment);
                await paymentRepo.SaveAsync();


                invoice.InvoiceStatus = InvoiceStatus.Paid;
                if (invoice.Appointment != null)
                {
                    // A later invoice (lab, pharmacy) must not reopen a completed appointment.
                    if (invoice.Appointment.Status == AppoinmentStatus.Pending)
                        invoice.Appointment.Status = AppoinmentStatus.Scheduled;
                    var relatedPrescriptions = await prescriptionRepo.GetAllAsync(
                        p => p.AppointmentId == invoice.AppointmentId && p.Status == PrescriptionStatus.PendingPayment
                    );

                    foreach (var pres in relatedPrescriptions.Data)
                    {
                        pres.Status = PrescriptionStatus.ReadyToDispense;
                    }
                }
                await invoiceRepo.SaveAsync();
                foreach (var item in invoice.Items)
                {
                    if (item.TestOrder != null &&
                        item.TestOrder.Status == TestOrderStatus.PendingPayment)
                    {
                        item.TestOrder.Status = TestOrderStatus.ReadyForProcessing;
                    }
                }
                await orderRepo.SaveAsync();
                await trans.CommitAsync();
                return MapPaymentToDto(payment);
            }
            catch
            {
                await trans.RollbackAsync();
                throw;
            }
        }

        public async Task<PaymentDto> GetPaymentByIdAsync(int paymentId, string userId, bool isPatient)
        {
            var payment = await paymentRepo.GetByIdAsync(
                p=> p.Id == paymentId,
                q => q.Include( p=> p.Invoice).ThenInclude(i => i.Patient)
                );

            if (payment == null) throw new KeyNotFoundException("Payment Not Found");
            if (isPatient)
            {
                
                if (payment.Invoice.Patient.UserId != userId)
                    throw new UnauthorizedAccessException("You are not allowed to view this payment.");
            }

            return MapPaymentToDto(payment);
        }

        public async Task<PaginationResult<PaymentDto>> GetPaymentsByInvoiceIdAsync(int invoiceId, string userId, bool isPatient,PaginationParams? paginationParams)
        {
            var invoice = await invoiceRepo.GetByIdAsync(
                I => I.Id == invoiceId,
                q => q.Include(i => i.Patient)
                );
            if (invoice == null) throw new KeyNotFoundException("Invoice Not Found");
            if (isPatient)
            {
                if (invoice.Patient.UserId != userId)
                    throw new UnauthorizedAccessException("You are not allowed to view payments for this invoice.");
            }
            var payments = await paymentRepo.GetAllAsync(
                p => p.InvoiceId == invoice.Id,
                paginationParams
                );

            return new PaginationResult<PaymentDto>
            {
                Data = payments.Data.Select(MapPaymentToDto).ToList(),
                TotalCount = payments.TotalCount,
                PageNumber = payments.PageNumber,
                PageSize = payments.PageSize
            };
                
        }

        private PaymentDto MapPaymentToDto(Payment payment)
        {
            return new PaymentDto
            {
                Id = payment.Id,
                InvoiceId = payment.InvoiceId,
                PaidAmount = payment.PaidAmount,
                RemainingAmount = payment.RemainingAmount,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod,
                PaymentStatus = payment.PaymentStatus,
                TransactionNumber = payment.TransactionNumber,
                Notes = payment.Notes
            };
        }
        

    }
}

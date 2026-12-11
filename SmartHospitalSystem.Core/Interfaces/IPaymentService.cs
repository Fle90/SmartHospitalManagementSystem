using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentDto> PayInvoiceAsync(CreatePaymentDto payment, string userId);
        Task<PaymentDto> GetPaymentByIdAsync(int paymentId, string userId, bool isPatient);
        Task<PaginationResult<PaymentDto>> GetPaymentsByInvoiceIdAsync(int invoiceId, string userId, bool isPatient,PaginationParams? paginationParams);
    }
}

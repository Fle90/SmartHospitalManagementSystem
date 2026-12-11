using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public  interface IInvoiceService
    {
        Task<InvoiceDto> CreateInvoiceForAppointmentAsync(int appointmentId);
        Task<InvoiceItemDto> AddLabTestToInvoiceAsync(int appointmentId, int labTestId,int orderId);
        Task<InvoiceItemDto> AddDrugToInvoiceAsync(int invoiceId, int drugId, int quantity);
        Task<InvoiceDto> GetInvoiceByIdAsync(int invoiceId, string userId, bool isPatient);
        Task<PaginationResult<InvoiceDto>> GetInvoicesByPatientIdAsync(string userId,PaginationParams? paginationParams);
        Task<decimal> CalculateInvoiceTotalAsync(int invoiceId);
        Task<PaginationResult<InvoiceDto>> GetAllInvoicesAsync(PaginationParams? paginationParams);


    }
}

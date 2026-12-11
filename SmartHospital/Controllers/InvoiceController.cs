using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using System.Security.Claims;

namespace SmartHospital.Controllers
{
    /// <summary>
    /// Provides endpoints to create and query invoices and invoice totals.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService invoiceService;

        public InvoiceController(IInvoiceService invoiceService)
        {
            this.invoiceService = invoiceService;
        }

        /// <summary>
        /// Retrieves an invoice by its identifier.
        /// </summary>
        [HttpGet("{id}")]
        [Authorize(Roles = "Patient,Admin,Manager")]
        public async Task<IActionResult> GetInvoice(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await invoiceService.GetInvoiceByIdAsync(id, userId, User.IsInRole("Patient"));
            return Ok(result);
        }

        /// <summary>
        /// Returns the signed-in patient's invoices.
        /// </summary>
        [HttpGet("Patient")]
        [Authorize(Roles = "Patient,Admin,Manager")]
        public async Task<IActionResult> GetInvoicesByPatientId([FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await invoiceService.GetInvoicesByPatientIdAsync(userId, paginationParams);
            return Ok(result);
        }

        /// <summary>
        /// Recalculates an invoice from its items and returns the amount to pay.
        /// </summary>
        [HttpGet("Total/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CalculateInvoiceTotal(int id)
        {
            decimal result = await invoiceService.CalculateInvoiceTotalAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// Creates the invoice for an appointment.
        /// </summary>
        [HttpPost("{id}")]
        [Authorize(Roles = "Doctor,Admin,Manager")]
        public async Task<IActionResult> CreateInvoiceForAppointment(int id)
        {
            var result = await invoiceService.CreateInvoiceForAppointmentAsync(id);
            return CreatedAtAction(nameof(GetInvoice), new { id = result.Id }, result);
        }
        /// <summary>
        /// Retrieves a paginated list of all invoices in the system, including details and totals, for administrative oversight and reporting purposes.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetAllInvoices([FromQuery] PaginationParams? paginationParams)
        {
            var result = await invoiceService.GetAllInvoicesAsync(paginationParams);
            return Ok(result);
        }
    }
}
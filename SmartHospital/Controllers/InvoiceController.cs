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
    /// <remarks>
    /// Business rules:
    /// - Creating or modifying invoices is restricted to clinical and administrative roles.
    /// - Invoice lines, totals and insurance calculations are performed in the invoice service.
    /// - Endpoints support retrieval by invoice id and patient id and allow administrative calculation of totals.
    /// </remarks>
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
        /// <remarks>
        /// - Accessible to Patient, Admin and Manager roles.
        /// - The service enforces that patients access only their own invoices.
        /// </remarks>
        /// <param name="id">Identifier of the invoice to retrieve.</param>
        /// <returns>Returns an <see cref="InvoiceDto"/> representing the invoice and its line items.</returns>
        /// <response code="200">Invoice returned successfully.</response>
        /// <response code="201">Not used by this endpoint (included for completeness).</response>
        /// <response code="400">Bad request - invalid invoice id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller is not permitted to view this invoice.</response>
        /// <response code="404">Not Found - invoice does not exist.</response>
        /// <response code="409">Conflict - request conflict.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("{id}")]
        [Authorize(Roles = "Patient,Admin,Manager")]
        public async Task<IActionResult> GetInvoice(int id)
        {
            var result = await invoiceService.GetInvoiceByIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves all invoices for a specific patient.
        /// </summary>
        /// <remarks>
        /// - Accessible to Patient, Admin and Manager roles.
        /// - Results may be paginated using query parameters; the service enforces patient-level access.
        /// </remarks>
        /// <param name="id">Patient identifier whose invoices are requested.</param>
        /// <param name="paginationParams">Optional pagination parameters.</param>
        /// <returns>Returns a collection of <see cref="InvoiceDto"/> for the patient.</returns>
        /// <response code="200">Invoices returned successfully.</response>
        /// <response code="201">Not used by this endpoint (included for completeness).</response>
        /// <response code="400">Bad request - invalid query or patient id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission to access these invoices.</response>
        /// <response code="404">Not Found - patient not found or no invoices available.</response>
        /// <response code="409">Conflict - request conflict.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Patient")]
        [Authorize(Roles = "Patient,Admin,Manager")]
        public async Task<IActionResult> GetInvoicesByPatientId([FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await invoiceService.GetInvoicesByPatientIdAsync(userId, paginationParams);
            return Ok(result);
        }

        /// <summary>
        /// Calculates the total due for a specific invoice, including insurance adjustments.
        /// </summary>
        /// <remarks>
        /// - Administrative endpoint (Admin role) for reconciliation and auditing.
        /// - Calculation includes line items, taxes and configured insurance coverage rules.
        /// </remarks>
        /// <param name="id">Identifier of the invoice to calculate the total for.</param>
        /// <returns>Returns the computed total as a decimal.</returns>
        /// <response code="200">Total calculated and returned as decimal.</response>
        /// <response code="201">Not used by this endpoint (included for completeness).</response>
        /// <response code="400">Bad request - invalid invoice id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks Admin role.</response>
        /// <response code="404">Not Found - invoice not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Total/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CalculateInvoiceTotal(int id)
        {
            decimal result = await invoiceService.CalculateInvoiceTotalAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new invoice for a completed appointment.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: Doctor, Admin, Manager.
        /// - The appointment must exist and be eligible for invoicing; service enforces business rules and line item generation.
        /// - Returns 201 Created with the created invoice.
        /// </remarks>
        /// <param name="id">Appointment identifier for which to create an invoice.</param>
        /// <returns>Returns the created <see cref="InvoiceDto"/> and Location header.</returns>
        /// <response code="201">Invoice created successfully.</response>
        /// <response code="200">Alternative success semantics.</response>
        /// <response code="400">Bad request - invalid appointment id or payload.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks required role.</response>
        /// <response code="404">Not Found - appointment not found or not eligible for invoice.</response>
        /// <response code="409">Conflict - invoice already exists or business rule prevents creation.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <param name="paginationParams">
        /// retrieves a paginated list of all invoices in the system, including details and totals, for administrative oversight and reporting purposes. The pagination parameters allow clients to specify the page number and page size for efficient data retrieval and navigation through large datasets of invoices.
        /// </param>
        /// <returns>
        /// Returns a paginated list of all invoices in the system, including details and totals, for administrative oversight and reporting purposes.
        /// </returns>
        /// <response code="200">Invoices returned successfully.</response>
        [HttpGet]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetAllInvoices([FromQuery] PaginationParams? paginationParams)
        {
            var result = await invoiceService.GetAllInvoicesAsync(paginationParams);
            return Ok(result);
        }
    }
}
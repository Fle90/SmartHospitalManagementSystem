using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using System.Security.Claims;

namespace SmartHospital.Controllers
{
    /// <summary>
    /// Exposes payment-related operations: retrieval and creation of payments.
    /// </summary>
    /// <remarks>
    /// Business notes:
    /// - Endpoints enforce role-based access: patients may view their own payments; managers and admins may view all.
    /// - Creating a payment typically updates invoice state and ledger entries via the payment service.
    /// - Validation and fraud checks are implemented by the payment service.
    /// </remarks>
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            this.paymentService = paymentService;
        }

        /// <summary>
        /// Retrieves a specific payment by identifier.
        /// </summary>
        /// <remarks>
        /// - Accessible to users in roles: Patient, Manager, Admin.
        /// - Patients are constrained to their own payments by the service layer.
        /// - Use this to fetch details for reconciliation or display on a patient account.
        /// </remarks>
        /// <param name="id">Payment identifier.</param>
        /// <returns>Returns a <see cref="PaymentDto"/> representing the payment details.</returns>
        /// <response code="200">Payment found and returned as <see cref="PaymentDto"/>.</response>
        /// <response code="201">Not used by this endpoint (included for completeness).</response>
        /// <response code="400">Bad request - invalid payment id format or parameters.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission to view this payment.</response>
        /// <response code="404">Not Found - payment with the specified id does not exist.</response>
        /// <response code="409">Conflict - request could not be completed due to a conflict.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("{id}")]
        [Authorize(Roles = "Patient,Manager,Admin")]
        public async Task<IActionResult> GetPayment(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isPatient = User.IsInRole("Patient");
            var result = await paymentService.GetPaymentByIdAsync(id, userId, isPatient);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves payments associated with a given invoice.
        /// </summary>
        /// <remarks>
        /// - Accessible to Patient, Manager and Admin roles.
        /// - Patients only see payments for invoices they own; service ensures access control and pagination support.
        /// - Useful for showing payment history and partial payments on an invoice.
        /// </remarks>
        /// <param name="id">Invoice identifier for which payments are requested.</param>
        /// <param name="paginationParams">Optional pagination parameters to limit the returned result set.</param>
        /// <returns>Returns a collection of <see cref="PaymentDto"/> for the specified invoice.</returns>
        /// <response code="200">Payments found and returned.</response>
        /// <response code="201">Not used by this endpoint (included for completeness).</response>
        /// <response code="400">Bad request - invalid invoice id or query parameters.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission to view these payments.</response>
        /// <response code="404">Not Found - invoice not found.</response>
        /// <response code="409">Conflict - request conflict.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Invoice/{id}")]
        [Authorize(Roles = "Patient,Manager,Admin")]
        public async Task<IActionResult> GetPaymentsByInvoiceId(int id, [FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isPatient = User.IsInRole("Patient");
            var result = await paymentService.GetPaymentsByInvoiceIdAsync(id, userId, isPatient, paginationParams);
            return Ok(result);
        }

        /// <summary>
        /// Records a payment for an invoice.
        /// </summary>
        /// <remarks>
        /// - Caller must be authenticated as a Patient.
        /// - The payment service validates invoice existence, outstanding balance, and chosen payment method.
        /// - On success the invoice payment state and ledger are updated and a created payment record is returned.
        /// </remarks>
        /// <param name="paymentDto">Payment creation DTO containing invoice id, payment method and optional metadata.</param>
        /// <returns>Returns the created <see cref="PaymentDto"/> and Location header pointing to <see cref="GetPayment"/>.</returns>
        /// <response code="200">Alternative success semantics; returns created payment in some flows.</response>
        /// <response code="201">Payment created successfully; returns created <see cref="PaymentDto"/>.</response>
        /// <response code="400">Bad request - invalid payload or validation failure.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks the Patient role.</response>
        /// <response code="404">Not Found - referenced invoice not found.</response>
        /// <response code="409">Conflict - duplicate payment or overpayment detected.</response>
        /// <response code="500">Internal Server Error - error during payment processing or gateway communication.</response>
        [HttpPost]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> PayInvoice(CreatePaymentDto paymentDto)
        {
            var payment = await paymentService.PayInvoiceAsync(paymentDto);

            return CreatedAtAction(nameof(GetPayment), new { id = payment.Id }, payment);
        }

    }
}

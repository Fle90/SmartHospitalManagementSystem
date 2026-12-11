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
        /// Pays an invoice that belongs to the signed-in patient.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> PayInvoice(CreatePaymentDto paymentDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var payment = await paymentService.PayInvoiceAsync(paymentDto, userId);

            return CreatedAtAction(nameof(GetPayment), new { id = payment.Id }, payment);
        }

    }
}

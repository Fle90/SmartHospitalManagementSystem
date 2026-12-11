using AutoMapper;
using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using System.Security.Claims;

namespace SmartHospital.Controllers
{
    /// <summary>
    /// Manages laboratory test orders and results.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class TestOrderController : ControllerBase
    {
        private readonly ITestOrderService testOrderService;
        private readonly IMapper mapper;
        private readonly IInvoiceService invoiceService;

        public TestOrderController(ITestOrderService testOrderService, IMapper mapper, IInvoiceService invoiceService)
        {
            this.testOrderService = testOrderService;
            this.mapper = mapper;
            this.invoiceService = invoiceService;
        }

        /// <summary>
        /// Returns the signed-in doctor's test orders.
        /// </summary>
        [HttpGet("Doctor")]
        [Authorize(Roles = "Doctor,LabTechnician")]
        public async Task<IActionResult> GetDoctorOrders( [FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await testOrderService.GetDoctorOrdersAsync( userId, paginationParams);
            return Ok(result);
        }

        /// <summary>
        /// Returns the signed-in patient's test orders.
        /// </summary>
        [HttpGet("Patient")]
        [Authorize(Roles = "Patient,LabTechnician")]
        public async Task<IActionResult> GetPatientOrders([FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await testOrderService.GetPatientOrdersAsync(userId, paginationParams);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a single test order by its identifier.
        /// </summary>
        [HttpGet("Order/{id}")]
        [Authorize]
        public async Task<IActionResult> GetOrder(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var order = await testOrderService.GetOrderByIdAsync(id, userId, User.IsInRole("Patient"));
            return Ok(order);
        }

        /// <summary>
        /// Places a new laboratory test order on behalf of a patient.
        /// </summary>
        [HttpPost("Order")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> PlaceNewOrder(TestOrderRequestDto testOrderRequestDto)
        {
            var order = await testOrderService.PlaceNewOrderAsync(testOrderRequestDto);

            return Ok(order);
        }

        /// <summary>
        /// Uploads a laboratory test result for a given order.
        /// </summary>
        [HttpPost("Result")]
        [Authorize(Roles = "LabTechnician")]
        public async Task<IActionResult> UploadTestResult([FromForm] TestResultUploadDto testResultUploadDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await testOrderService.UploadTestResultAsync(userId, testResultUploadDto);
            var resultDto = mapper.Map<TestResultDto>(result);
            return CreatedAtAction(nameof(GetTestResultById), new { id = result.Id }, resultDto);
        }

        /// <summary>
        /// Retrieves a test result by its identifier.
        /// </summary>
        [HttpGet("Result/{id}")]
        [Authorize]
        public async Task<IActionResult> GetTestResultById(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await testOrderService.GetTestResultByIdAsync(id, userId, User.IsInRole("Patient"));

            return Ok(result);
        }

        /// <summary>
        /// Retrieves the test result associated with a specified test order.
        /// </summary>
        [HttpGet("Result/Order/{id}")]
        [Authorize(Roles = "Doctor,Patient")]
        public async Task<IActionResult> GetTestResultByOrderId(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isPatient = User.IsInRole("Patient");
            var result = await testOrderService.GetTestResultByOrderIdAsync(id, userId, isPatient);

            return Ok(result);
        }

        /// <summary>
        /// Returns orders ready for processing. Managers get all orders.
        /// </summary>
        [HttpGet("Orders")]
        [Authorize(Roles = "LabTechnician,Manager")]
        public async Task<IActionResult> GetAllOrders([FromQuery] PaginationParams? paginationParams)
        {
            var role = User.IsInRole("Manager");
            var result = await testOrderService.GetAllOrdersAsync(role,paginationParams);
            return Ok(result);
        }
        /// <summary>
        /// Retrieves test orders associated with a specific Appointment.
        /// </summary>
        [HttpGet("Appointment{id}")]
        [Authorize(Roles = "Doctor,Patient")]
        public async Task<IActionResult> GetAppointmentOrders(int id , [FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await testOrderService.GetAppointmentOrdersAsync(id, userId, User.IsInRole("Patient"), paginationParams);
            return Ok(result);
        }
    }
}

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
    /// <remarks>
    /// - Doctors place orders for patients; lab technicians upload and manage results.
    /// - Access to orders and results is enforced by service layer using caller identity and role.
    /// - Actions may create clinical and billing events.
    /// </remarks>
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
        /// Retrieves test orders associated with a specific doctor.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: Doctor, LabTechnician.
        /// - Doctors see their own orders; lab technicians see orders for processing.
        /// - Results can be paginated with query parameters.
        /// </remarks>
        /// <param name="id">Doctor identifier whose orders are requested.</param>
        /// <param name="paginationParams">Optional pagination parameters to limit results.</param>
        /// <returns>Returns a collection of test order summaries or detailed objects.</returns>
        /// <response code="200">Orders returned successfully.</response>
        /// <response code="201">Not used by this endpoint (included for completeness).</response>
        /// <response code="400">Bad request - invalid parameters.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks required role.</response>
        /// <response code="404">Not Found - doctor or orders not found.</response>
        /// <response code="409">Conflict - request conflict.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Doctor")]
        [Authorize(Roles = "Doctor,LabTechnician")]
        public async Task<IActionResult> GetDoctorOrders( [FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await testOrderService.GetDoctorOrdersAsync( userId, paginationParams);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves test orders for a given patient.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: Patient, LabTechnician.
        /// - Patients may access their own orders; lab technicians may access orders for processing.
        /// - Use pagination for long histories.
        /// </remarks>
        /// <param name="id">Patient identifier whose orders are requested.</param>
        /// <param name="paginationParams">Optional pagination parameters.</param>
        /// <returns>Returns a collection of test orders for the patient.</returns>
        /// <response code="200">Orders returned successfully.</response>
        /// <response code="201">Not used by this endpoint (included for completeness).</response>
        /// <response code="400">Bad request - invalid parameters.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller not permitted to view these orders.</response>
        /// <response code="404">Not Found - patient or orders not found.</response>
        /// <response code="409">Conflict - request conflict.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Patient")]
        [Authorize(Roles = "Patient,LabTechnician")]
        public async Task<IActionResult> GetPatientOrders([FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isLab = User.IsInRole("LabTechnician");
            var result = await testOrderService.GetPatientOrdersAsync(userId, paginationParams);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a single test order by its identifier.
        /// </summary>
        /// <remarks>
        /// - Any authenticated user may call; the service enforces access control for the returned order.
        /// </remarks>
        /// <param name="id">Test order identifier.</param>
        /// <returns>Returns the test order DTO if authorized.</returns>
        /// <response code="200">Order returned successfully.</response>
        /// <response code="201">Not used by this endpoint (included for completeness).</response>
        /// <response code="400">Bad request - invalid id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller not permitted to view order.</response>
        /// <response code="404">Not Found - order not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Order/{id}")]
        [Authorize]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await testOrderService.GetOrderByIdAsync(id);
            return Ok(order);
        }

        /// <summary>
        /// Places a new laboratory test order on behalf of a patient.
        /// </summary>
        /// <remarks>
        /// - Caller must be in the Doctor role.
        /// - The service validates test existence and patient eligibility; placing an order may generate billing events.
        /// </remarks>
        /// <param name="testOrderRequestDto">Request DTO that contains order details (patient, test, optional appointment).</param>
        /// <returns>Returns the created test order (service-defined DTO).</returns>
        /// <response code="201">Created - order placed successfully (or 200/Ok depending on service semantics).</response>
        /// <response code="200">Order placed successfully and returned.</response>
        /// <response code="400">Bad request - invalid payload.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks Doctor role.</response>
        /// <response code="404">Not Found - referenced resources (test, patient) not found.</response>
        /// <response code="409">Conflict - duplicate or conflicting order.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Caller must be a LabTechnician.
        /// - The service validates that a single result is not uploaded twice and enforces required fields based on result type.
        /// - File uploads are persisted by the storage subsystem and referenced by result DTO.
        /// </remarks>
        /// <param name="testResultUploadDto">DTO containing result content and the associated order id.</param>
        /// <returns>Returns the created <see cref="TestResultDto"/> with storage URL when applicable.</returns>
        /// <response code="201">Result uploaded and created successfully.</response>
        /// <response code="200">Alternative success semantics.</response>
        /// <response code="400">Bad request - invalid payload or missing required fields for the selected result type.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks LabTechnician role.</response>
        /// <response code="404">Not Found - associated order not found.</response>
        /// <response code="409">Conflict - result already exists for this order.</response>
        /// <response code="500">Internal Server Error - error saving file or result.</response>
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
        /// <remarks>
        /// - Authenticated users may call; service enforces access control depending on role and ownership.
        /// </remarks>
        /// <param name="id">Test result identifier.</param>
        /// <returns>Returns a <see cref="TestResultDto"/> containing numeric/text/file result details.</returns>
        /// <response code="200">Result returned successfully.</response>
        /// <response code="400">Bad request - invalid id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="404">Not Found - result not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Result/{id}")]
        [Authorize]
        public async Task<IActionResult> GetTestResultById(int id)
        {
            var result = await testOrderService.GetTestResultByIdAsync(id);

            return Ok(result);
        }

        /// <summary>
        /// Retrieves the test result associated with a specified test order.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: Doctor and Patient (and service enforces ownership checks).
        /// - Useful for retrieving the laboratory outcome for a specific order reference.
        /// </remarks>
        /// <param name="id">Test order identifier whose result is requested.</param>
        /// <returns>Returns the test result DTO for the order.</returns>
        /// <response code="200">Result returned successfully.</response>
        /// <response code="400">Bad request - invalid id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller not authorized to view this result.</response>
        /// <response code="404">Not Found - order or result not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// Retrieves all test orders (for lab technicians).
        /// </summary>
        /// <remarks>
        /// - Role required: LabTechnician.
        /// - Endpoint supports pagination to navigate large datasets.
        /// </remarks>
        /// <param name="paginationParams">Optional pagination parameters.</param>
        /// <returns>Returns a collection of all test orders visible to the caller.</returns>
        /// <response code="200">Orders returned successfully.</response>
        /// <response code="400">Bad request - invalid query parameters.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks LabTechnician role.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Roles allowed: Doctor, Patient.
        /// - Results can be paginated with query parameters.
        /// </remarks>
        /// <param name="id">"Appointment identifier where orders are requested.</param>
        /// <param name="paginationParams">Optional pagination parameters to limit results.</param>
        /// <returns>Returns a collection of test order summaries or detailed objects.</returns>
        /// <response code="200">Orders returned successfully.</response>
        /// <response code="201">Not used by this endpoint (included for completeness).</response>
        /// <response code="400">Bad request - invalid parameters.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks required role.</response>
        /// <response code="404">Not Found - doctor or orders not found.</response>
        /// <response code="409">Conflict - request conflict.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Appointment{id}")]
        [Authorize(Roles = "Doctor,Patient")]
        public async Task<IActionResult> GetAppointmentOrders(int id , [FromQuery] PaginationParams? paginationParams)
        {
            var result = await testOrderService.GetAppointmentOrdersAsync( id ,paginationParams);
            return Ok(result);
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using System.Security.Claims;


namespace SmartHospital.Controllers
{
    /// <summary>
    /// API endpoints to manage appointments for patients and doctors.
    /// </summary>
    /// <remarks>
    /// Business overview:
    /// - Provides endpoints to list, book, cancel and complete appointments.
    /// - Role-based authorization restricts access to administrative, clinical and patient operations.
    /// - Business validations (availability, notice periods, billing impacts) are enforced by domain services invoked by these endpoints.
    /// </remarks>
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IInvoiceService invoiceService;

        public AppointmentController(IAppointmentService appointmentService,IInvoiceService invoiceService)
        {
            _appointmentService = appointmentService;
            this.invoiceService = invoiceService;
        }

        /// <summary>
        /// Retrieves all appointments in the system.
        /// </summary>
        /// <remarks>
        /// - Intended for administrative reporting and management.
        /// - Results may be large; prefer using pagination parameters to limit the set.
        /// - Only users in Admin or Manager roles may call this endpoint.
        /// </remarks>
        /// <param name="paginationParams">Optional pagination parameters (page, pageSize, etc.) supplied via query string.</param>
        /// <returns>Returns a collection of <see cref="AppointmentDto"/> describing scheduled appointments.</returns>
        /// <response code="200">Returns a collection of appointment DTOs.</response>
        /// <response code="400">Bad request — invalid query parameters such as invalid pagination values.</response>
        /// <response code="401">Unauthorized — authentication is required.</response>
        /// <response code="403">Forbidden — caller does not have Admin or Manager role.</response>
        /// <response code="404">Not Found — resource not found (rare for listing endpoints).</response>
        /// <response code="409">Conflict — request conflict.</response>
        /// <response code="500">Internal Server Error — unexpected error while retrieving appointments.</response>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAllAppointments([FromQuery] PaginationParams? paginationParams)
        {
            var appointments = await _appointmentService.GetAllAppointmentsAsync(paginationParams);
            return Ok(appointments);
        }

        /// <summary>
        /// Retrieves all scheduled appointments for a specified doctor.
        /// </summary>
        /// <remarks>
        /// - Accessible to Admin, Manager and the Doctor themself.
        /// - The service enforces that a doctor sees only their permitted records; use the returned list for daily workflow or historical review.
        /// </remarks>
        /// <param name="doctorId">Identifier of the doctor whose appointments are requested (route).</param>
        /// <param name="paginationParams">Optional pagination parameters provided via query string.</param>
        /// <returns>Returns a collection of <see cref="AppointmentDto"/> for the specified doctor.</returns>
        /// <response code="200">Returns the doctor's appointment DTOs.</response>
        /// <response code="400">Bad request — invalid doctor identifier or query.</response>
        /// <response code="401">Unauthorized — authentication is required.</response>
        /// <response code="403">Forbidden — caller lacks Admin/Manager/Doctor role or permission.</response>
        /// <response code="404">Not Found — specified doctor does not exist.</response>
        /// <response code="409">Conflict — request conflict.</response>
        /// <response code="500">Internal Server Error — unexpected error.</response>
        [HttpGet("doctor")]
        [Authorize(Roles = "Admin,Manager,Doctor")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetDoctorAppointments([FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var appointments = await _appointmentService.GetAllDoctorAppointmentsAsync(userId,paginationParams);
            return Ok(appointments);
        }

        /// <summary>
        /// Retrieves all scheduled appointments for a specified patient.
        /// </summary>
        /// <remarks>
        /// - Accessible to Patient.
        /// - Suitable for patient-facing views showing upcoming and historical bookings.
        /// </remarks>
        /// <param name="patientId">Identifier of the patient whose appointments are requested (route).</param>
        /// <param name="paginationParams">Optional pagination parameters supplied via query string.</param>
        /// <returns>Returns a collection of <see cref="AppointmentDto"/> for the specified patient.</returns>
        /// <response code="200">Returns the patient's appointment DTOs.</response>
        /// <response code="400">Bad request — invalid patient identifier.</response>
        /// <response code="401">Unauthorized — authentication is required.</response>
        /// <response code="403">Forbidden — caller lacks the required role or permission.</response>
        /// <response code="404">Not Found — specified patient does not exist.</response>
        /// <response code="409">Conflict — request conflict.</response>
        /// <response code="500">Internal Server Error — unexpected error.</response>
        [HttpGet("patient")]
        [Authorize(Roles = "Patient")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetPatientAppointments([FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var appointments = await _appointmentService.GetAllPatientAppointmentsAsync(userId,paginationParams);
            return Ok(appointments);
        }

        /// <summary>
        /// Books a new appointment for a patient with a specified doctor.
        /// </summary>
        /// <remarks>
        /// - Caller must be authenticated as a Patient.
        /// - The appointment service validates doctor availability and business rules; successful booking may create an invoice.
        /// - This endpoint returns a combined response containing the created appointment and its generated invoice.
        /// </remarks>
        /// <param name="scheduleAppointment">Request body containing the doctor id, patient id and preferred date/time.</param>
        /// <returns>Returns a <see cref="BookingResponseDto"/> containing the created <see cref="AppointmentDto"/> and the associated <see cref="InvoiceDto"/>.</returns>
        /// <response code="200">Booking processed successfully; returns booking and invoice details.</response>
        /// <response code="201">Created — alternative semantics if service returns created responses (not used here but relevant for some flows).</response>
        /// <response code="400">Bad request — invalid payload or validation failure.</response>
        /// <response code="401">Unauthorized — authentication is required.</response>
        /// <response code="403">Forbidden — caller does not have the Patient role.</response>
        /// <response code="404">Not Found — doctor or patient not found.</response>
        /// <response code="409">Conflict — requested time slot is not available or booking conflict detected.</response>
        /// <response code="500">Internal Server Error — unexpected error while booking or invoicing.</response>
        [HttpPost]
        [Authorize(Roles = "Patient")]
        public async Task<ActionResult> BookAppointment([FromBody] BookAppointmentDto scheduleAppointment)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            DateTime? requestedTime = null;
            if (!string.IsNullOrWhiteSpace(scheduleAppointment?.PreferredDateTime))
            {
                if (!DateTime.TryParse(scheduleAppointment.PreferredDateTime, out var parsedTime))
                    throw new InvalidOperationException("Invalid appointment date/time format.");
                requestedTime = DateTime.SpecifyKind(parsedTime, DateTimeKind.Unspecified);
            }

            var success = await _appointmentService.BookAppointmentAsync(scheduleAppointment.DoctorId, requestedTime, userId);
            var invoice = await invoiceService.CreateInvoiceForAppointmentAsync(success.Id);

            var response = new BookingResponseDto
            {
                Appointment = success,
                Invoice = invoice
            };
            return Ok(response);
        }

        /// <summary>
        /// Cancels an existing appointment.
        /// </summary>
        /// <remarks>
        /// - Patients may cancel their own appointments; doctors may cancel appointments they are assigned to.
        /// - Cancellation may trigger billing adjustments or refunds; invoicing actions are handled outside this controller.
        /// - The authenticated user's id is used for permission checks by the service.
        /// </remarks>
        /// <param name="appointmentId">Identifier of the appointment to cancel (route).</param>
        /// <returns>Returns a confirmation message on successful cancellation.</returns>
        /// <response code="200">Appointment canceled successfully.</response>
        /// <response code="400">Bad request — invalid appointment identifier.</response>
        /// <response code="401">Unauthorized — authentication is required.</response>
        /// <response code="403">Forbidden — caller is not authorized to cancel this appointment.</response>
        /// <response code="404">Not Found — appointment not found.</response>
        /// <response code="409">Conflict — appointment cannot be canceled due to business rules (e.g., billing state).</response>
        /// <response code="500">Internal Server Error — unexpected error.</response>
        [HttpPut("cancel/{appointmentId}")]
        [Authorize(Roles = "Patient,Doctor")]
        public async Task<ActionResult> CancelAppointment(int appointmentId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            await _appointmentService.CancelAppointmentAsync(appointmentId, userId);
            return Ok("Appointment canceled successfully.");
        }

        /// <summary>
        /// Marks an appointment as completed by the attending doctor.
        /// </summary>
        /// <remarks>
        /// - Only a doctor assigned to the appointment may complete it.
        /// - Completing an appointment may trigger billing capture and clinical workflows handled by downstream services.
        /// </remarks>
        /// <param name="appointmentNoteDto">Request body containing notes or observations related to the completed appointment.</param>
        /// <param name="appointmentId">Identifier of the appointment to mark completed (route).</param>
        /// <returns>Returns a confirmation message when the appointment is marked completed.</returns>
        /// <response code="200">Appointment marked as completed.</response>
        /// <response code="400">Bad request — invalid appointment identifier.</response>
        /// <response code="401">Unauthorized — authentication is required.</response>
        /// <response code="403">Forbidden — caller is not the assigned doctor or lacks permission.</response>
        /// <response code="404">Not Found — appointment not found.</response>
        /// <response code="409">Conflict — appointment cannot be completed due to current state.</response>
        /// <response code="500">Internal Server Error — unexpected error.</response>
        [HttpPut("complete/{appointmentId}")]
        [Authorize(Roles = "Doctor")]
        public async Task<ActionResult> CompleteAppointment(int appointmentId, AppointmentNoteDto appointmentNoteDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            await _appointmentService.CompleteAppointmentAsync(appointmentId, userId, appointmentNoteDto);
            return Ok("Appointment completed successfully.");
        }

        /// <summary>
        /// Retrieves the total number of appointments.
        /// </summary>
        /// <remarks>
        /// - Administrative endpoint for dashboards and reporting.
        /// - Prefer server-side counting to avoid loading large datasets into memory.
        /// </remarks>
        /// <returns>Returns an integer count of all appointments.</returns>
        /// <response code="200">Returns the total count as integer.</response>
        /// <response code="400">Bad request — invalid query (not typical for this endpoint).</response>
        /// <response code="401">Unauthorized — authentication is required.</response>
        /// <response code="403">Forbidden — caller lacks Admin or Manager role.</response>
        /// <response code="500">Internal Server Error — unexpected error.</response>
        [HttpGet("count")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<int>> GetAppointmentCount()
        {
            int count = await _appointmentService.GetAppointmentCountAsync();
            return Ok(count);
        }

        /// <summary>
        /// Retrieves all completed appointments.
        /// </summary>
        /// <remarks>
        /// - Intended for reporting and reconciliation; completed appointments are typically billed and closed.
        /// - Accessible to administrative roles only.
        /// </remarks>
        /// <param name="paginationParams">Optional pagination parameters supplied via query string.</param>
        /// <returns>Returns a collection of completed <see cref="AppointmentDto"/>.</returns>
        /// <response code="200">Completed appointments returned successfully.</response>
        /// <response code="400">Bad request — invalid query.</response>
        /// <response code="401">Unauthorized — authentication is required.</response>
        /// <response code="403">Forbidden — caller lacks Admin or Manager role.</response>
        /// <response code="500">Internal Server Error — unexpected error.</response>
        [HttpGet("completed")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAllCompletedAppointments([FromQuery] PaginationParams? paginationParams)
        {
            var appointments = await _appointmentService.GetAllCompletedAppointmentsAsync(paginationParams);
            return Ok(appointments);
        }

        /// <summary>
        /// Retrieves all canceled appointments.
        /// </summary>
        /// <remarks>
        /// - Useful for audit and refund reconciliation; canceled appointments may have associated billing adjustments.
        /// - Accessible to administrative roles.
        /// </remarks>
        /// <param name="paginationParams">Optional pagination parameters supplied via query string.</param>
        /// <returns>Returns a collection of canceled <see cref="AppointmentDto"/>.</returns>
        /// <response code="200">Canceled appointments returned successfully.</response>
        /// <response code="400">Bad request — invalid query.</response>
        /// <response code="401">Unauthorized — authentication is required.</response>
        /// <response code="403">Forbidden — caller lacks Admin or Manager role.</response>
        /// <response code="500">Internal Server Error — unexpected error.</response>
        [HttpGet("canceled")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAllCanceledAppointments([FromQuery] PaginationParams? paginationParams)
        {
            var appointments = await _appointmentService.GetAllCanceledAppointmentsAsync(paginationParams);
            return Ok(appointments);
        }

        /// <summary>
        /// Retrieves all completed appointments for a specific patient.
        /// </summary>
        /// <remarks>
        /// - Accessible to Patient .
        /// - Service enforces that patients only see their own completed appointment history.
        /// </remarks>
        /// <param name="patientId">Patient identifier whose completed appointments are requested (route).</param>
        /// <param name="paginationParams">Optional pagination parameters supplied via query string.</param>
        /// <returns>Returns a collection of completed <see cref="AppointmentDto"/> for the patient.</returns>
        /// <response code="200">Completed patient appointments returned successfully.</response>
        /// <response code="400">Bad request — invalid patient id or query.</response>
        /// <response code="401">Unauthorized — authentication is required.</response>
        /// <response code="403">Forbidden — caller lacks permission.</response>
        /// <response code="404">Not Found — patient not found.</response>
        /// <response code="500">Internal Server Error — unexpected error.</response>
        [HttpGet("patient/completed")]
        [Authorize(Roles = "Patient")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAllCompletedPatientAppointments( [FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var appointments = await _appointmentService.GetAllCompletedPatientAppointmentsAsync(userId, paginationParams);
            return Ok(appointments);
        }

        /// <summary>
        /// Retrieves all canceled appointments for a specific patient.
        /// </summary>
        /// <remarks>
        /// - Accessible to Patient .
        /// - Useful for auditing cancellations and assessing financial impact.
        /// </remarks>
        /// <param name="patientId">Patient identifier whose canceled appointments are requested (route).</param>
        /// <param name="paginationParams">Optional pagination parameters supplied via query string.</param>
        /// <returns>Returns a collection of canceled <see cref="AppointmentDto"/> for the patient.</returns>
        /// <response code="200">Canceled patient appointments returned successfully.</response>
        /// <response code="400">Bad request — invalid patient id or query.</response>
        /// <response code="401">Unauthorized — authentication is required.</response>
        /// <response code="403">Forbidden — caller lacks permission.</response>
        /// <response code="404">Not Found — patient not found.</response>
        /// <response code="500">Internal Server Error — unexpected error.</response>
        [HttpGet("patient/canceled")]
        [Authorize(Roles = "Patient")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAllCanceledPatientAppointments([FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var appointments = await _appointmentService.GetAllCanceledPatientAppointmentsAsync(userId, paginationParams);
            return Ok(appointments);
        }
        /// <summary>
        /// Retrieves the medical history of a specific patient for the authenticated doctor.
        /// The returned history includes completed appointments along with their related prescriptions,
        /// test orders, and test results.
        /// </summary>
        /// <param name="patientId">The unique identifier of the patient.</param>
        /// <returns>
        /// An <see cref="ActionResult{TValue}"/> containing a <see cref="MedicalRecordViewDto"/> object
        /// that represents the patient's medical history.
        /// </returns>
        /// <response code="200">Returns the patient's medical history successfully.</response>
        /// <response code="401">Returned when the user is not authenticated.</response>
        /// <response code="403">Returned when the authenticated user is not authorized as a doctor.</response>
        /// <response code="404">Returned when the doctor or patient is not found.</response>
        [HttpGet("patients/{patientId}/medical-history")]
        [Authorize(Roles = "Doctor")]
        public async Task<ActionResult<MedicalRecordViewDto>> GetPatientMedicalHistory(int patientId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _appointmentService.GetPatientAppointmentsMedicalViewAsync(userId,patientId);
            return Ok(result);
        }

    }
}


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
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAllAppointments([FromQuery] PaginationParams? paginationParams)
        {
            var appointments = await _appointmentService.GetAllAppointmentsAsync(paginationParams);
            return Ok(appointments);
        }

        /// <summary>
        /// Returns the signed-in doctor's scheduled appointments.
        /// </summary>
        [HttpGet("doctor")]
        [Authorize(Roles = "Admin,Manager,Doctor")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetDoctorAppointments([FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var appointments = await _appointmentService.GetAllDoctorAppointmentsAsync(userId,paginationParams);
            return Ok(appointments);
        }

        /// <summary>
        /// Returns the signed-in patient's pending and scheduled appointments.
        /// </summary>
        [HttpGet("patient")]
        [Authorize(Roles = "Patient")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetPatientAppointments([FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var appointments = await _appointmentService.GetAllPatientAppointmentsAsync(userId,paginationParams);
            return Ok(appointments);
        }

        /// <summary>
        /// Books an appointment for the signed-in patient and creates its invoice.
        /// </summary>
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
        [HttpGet("canceled")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAllCanceledAppointments([FromQuery] PaginationParams? paginationParams)
        {
            var appointments = await _appointmentService.GetAllCanceledAppointmentsAsync(paginationParams);
            return Ok(appointments);
        }

        /// <summary>
        /// Returns the signed-in patient's completed appointments.
        /// </summary>
        [HttpGet("patient/completed")]
        [Authorize(Roles = "Patient")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAllCompletedPatientAppointments( [FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var appointments = await _appointmentService.GetAllCompletedPatientAppointmentsAsync(userId, paginationParams);
            return Ok(appointments);
        }

        /// <summary>
        /// Returns the signed-in patient's canceled appointments.
        /// </summary>
        [HttpGet("patient/canceled")]
        [Authorize(Roles = "Patient")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAllCanceledPatientAppointments([FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var appointments = await _appointmentService.GetAllCanceledPatientAppointmentsAsync(userId, paginationParams);
            return Ok(appointments);
        }
        /// <summary>
        /// Retrieves the medical history of a specific patient for the authenticated doctor. The returned history includes completed appointments along with their related prescriptions, test orders, and test results.
        /// </summary>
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


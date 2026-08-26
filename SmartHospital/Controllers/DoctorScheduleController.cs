using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using System.Security.Claims;

namespace SmartHospital.Controllers
{
    /// <summary>
    /// Manages doctor schedules used for appointment availability.
    /// </summary>
    /// <remarks>
    /// - Retrieval is available to authenticated users.
    /// - Only Doctors and Admins may create/update schedules.
    /// - Schedule changes may affect booking availability; service performs conflict checks.
    /// </remarks>
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorScheduleController : ControllerBase
    {
        private readonly IDoctorScheduleService scheduleService;

        public DoctorScheduleController(IDoctorScheduleService scheduleService)
        {
            this.scheduleService = scheduleService;
        }

        /// <summary>
        /// Retrieves the working schedule for a specified doctor.
        /// </summary>
        /// <remarks>
        /// - Returns configured working days and available time slots for the doctor.
        /// - Useful for building booking UIs and calendar displays.
        /// </remarks>
        /// <param name="doctorId">Identifier of the doctor whose schedule is requested.</param>
        /// <returns>Returns a collection of <see cref="DoctorScheduleDto"/> representing availability.</returns>
        /// <response code="200">Schedule returned successfully.</response>
        /// <response code="400">Bad request - invalid doctor id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="404">Not Found - schedule or doctor not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("{doctorId}")]
        [Authorize]
        public async Task<IActionResult> GetSchedule(int doctorId)
        {
            return Ok(await scheduleService.GetDoctorScheduleAsync(doctorId));
        }
        /// <summary>
        /// Retrieves the working schedule for a specified doctor.
        /// </summary>
        /// <remarks>
        /// - Returns configured working days and available time slots for the doctor.
        /// - Useful for building booking UIs and calendar displays.
        /// </remarks>
        /// <returns>Returns a collection of <see cref="DoctorScheduleDto"/> representing availability.</returns>
        /// <response code="200">Schedule returned successfully.</response>
        /// <response code="400">Bad request - invalid doctor id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="404">Not Found - schedule or doctor not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> GetSchedules()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Ok(await scheduleService.GetDoctorSchedulesAsync(userId));
        }
        /// <summary>
        /// Creates or updates a doctor's schedule.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: Doctor, Admin.
        /// - The provided schedules will replace or merge with existing entries as implemented by the service.
        /// - Conflict detection (overlapping slots) is performed by the service.
        /// </remarks>
        /// <param name="schedules">List of schedule DTOs describing availability windows.</param>
        /// <returns>Returns confirmation message when the schedule is saved successfully.</returns>
        /// <response code="200">Schedule saved successfully.</response>
        /// <response code="400">Bad request - invalid payload or validation errors.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks Doctor or Admin role.</response>
        /// <response code="404">Not Found - doctor not found.</response>
        /// <response code="409">Conflict - schedule conflicts detected.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> SaveSchedule(
            int doctorId,
            List<DoctorScheduleDto> schedules)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            await scheduleService.AddOrUpdateScheduleAsync(userId,schedules);
            return Ok("Schedule saved successfully");
        }
    }
}

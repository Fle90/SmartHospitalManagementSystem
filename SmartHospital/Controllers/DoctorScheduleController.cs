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
        [HttpGet("{doctorId}")]
        [Authorize]
        public async Task<IActionResult> GetSchedule(int doctorId)
        {
            return Ok(await scheduleService.GetDoctorScheduleAsync(doctorId));
        }
        /// <summary>
        /// Returns the signed-in doctor's schedule.
        /// </summary>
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

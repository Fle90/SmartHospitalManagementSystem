using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SmartHospital.Controllers
{
    /// <summary>
    /// Endpoints for managing doctor profiles, searches and specializations.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService doctorService;

        public DoctorController(IDoctorService doctorService)
        {
            this.doctorService = doctorService;
        }

        /// <summary>
        /// Updates an existing doctor's profile information.
        /// </summary>
        [HttpPut]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> UpdateDoctor( [FromBody] UpdateDoctorDto updatedoctorDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            await doctorService.UpdateDoctorAsync(updatedoctorDto, userId);
            return NoContent();
        }

        /// <summary>
        /// Returns all available medical specializations.
        /// </summary>
        [HttpGet("Specializations")]
        [Authorize]
        public async Task<IActionResult> GetAllSpecializations([FromQuery] PaginationParams? paginationParams)
        {
            return Ok(await doctorService.GetSpecializationsAsync(paginationParams));
        }

        /// <summary>
        /// Retrieves doctors filtered by specialization.
        /// </summary>
        [HttpGet("By-Specialization/{Id}")]
        [Authorize]
        public async Task<IActionResult> GetDoctorsBySpecializationId(int Id, [FromQuery] PaginationParams? paginationParams)
        {
            return Ok(await doctorService.GetDoctorBySpecialization(Id, paginationParams));
        }

        /// <summary>
        /// Searches doctors by name (partial or full).
        /// </summary>
        [HttpGet("Search/{Name}")]
        [Authorize]
        public async Task<IActionResult> GetDoctorsByName(string Name, [FromQuery] PaginationParams? paginationParams)
        {
            return Ok(await doctorService.GetDoctorByNameAsync(Name, paginationParams));
        }

        /// <summary>
        /// Returns the signed-in doctor's profile.
        /// </summary>
        [HttpGet("s")]
        [Authorize]
        public async Task<IActionResult> GetDoctorById()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var doctor = await doctorService.GetDoctorByIdAsync(userId);

            return Ok(doctor);
        }

        /// <summary>
        /// Retrieves a paginated list of doctors.
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllDoctors([FromQuery] PaginationParams? paginationParams)
        {
            return Ok(await doctorService.GetAllDoctorsAsync(paginationParams));
        }

        /// <summary>
        /// Deletes the signed-in user's doctor profile.
        /// </summary>
        [HttpDelete]
        [Authorize(Roles = "Doctor,Admin,Manager")]
        public async Task<IActionResult> DeleteDoctor()
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await doctorService.DeleteDoctorAsync( userid);
            return NoContent();
        }
        /// <summary>
        /// Retrieves doctors filtered by specialization Name.
        /// </summary>
        [HttpGet("By-SpecializationName/{name}")]
        [Authorize]
        public async Task<IActionResult> GetDoctorsBySpecializationName(string name, [FromQuery] PaginationParams? paginationParams)
        {
            return Ok(await doctorService.GetDoctorBySpecializationNameAsync(name, paginationParams));
        }
    }
}

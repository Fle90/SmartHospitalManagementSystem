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
    /// <remarks>
    /// - Administrative operations are restricted to Admin role; search and retrieval are open to authenticated users.
    /// - Updating or deleting a doctor may have downstream effects on appointments and schedules; handled by the service layer.
    /// </remarks>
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
        /// <remarks>
        /// - Roles allowed: Admin and Doctor (doctor may update own record).
        /// - Service enforces authorization, auditing and business rules.
        /// - Returns 204 No Content on success.
        /// </remarks>
        /// <param name="id">Identifier of the doctor to update.</param>
        /// <param name="updatedoctorDto">DTO containing updated doctor profile data.</param>
        /// <returns>No content if update succeeds.</returns>
        /// <response code="204">Doctor updated successfully.</response>
        /// <response code="400">Bad request - invalid payload.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="404">Not Found - doctor not found.</response>
        /// <response code="409">Conflict - update conflict.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Accessible to any authenticated user.
        /// - Intended for profile creation and search filters.
        /// </remarks>
        /// <param name="paginationParams">Optional pagination parameters.</param>
        /// <returns>Returns a collection of <see cref="SpecializationDto"/>.</returns>
        /// <response code="200">Specializations returned successfully.</response>
        /// <response code="400">Bad request - invalid query.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Specializations")]
        [Authorize]
        public async Task<IActionResult> GetAllSpecializations([FromQuery] PaginationParams? paginationParams)
        {
            return Ok(await doctorService.GetSpecializationsAsync(paginationParams));
        }

        /// <summary>
        /// Retrieves doctors filtered by specialization.
        /// </summary>
        /// <remarks>
        /// - Useful for appointment booking and directory listing.
        /// - Accessible to any authenticated user.
        /// </remarks>
        /// <param name="Id">Specialization identifier used to filter doctors.</param>
        /// <param name="paginationParams">Optional pagination parameters.</param>
        /// <returns>Returns a collection of <see cref="DoctorDto"/> matching the specialization.</returns>
        /// <response code="200">Doctors returned successfully.</response>
        /// <response code="400">Bad request - invalid id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="404">Not Found - specialization not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("By-Specialization/{Id}")]
        [Authorize]
        public async Task<IActionResult> GetDoctorsBySpecializationId(int Id, [FromQuery] PaginationParams? paginationParams)
        {
            return Ok(await doctorService.GetDoctorBySpecialization(Id, paginationParams));
        }

        /// <summary>
        /// Searches doctors by name (partial or full).
        /// </summary>
        /// <remarks>
        /// - Performs case-insensitive search; consider pagination for large result sets.
        /// - Accessible to any authenticated user.
        /// </remarks>
        /// <param name="Name">Search string for doctor name or partial name.</param>
        /// <param name="paginationParams">Optional pagination parameters.</param>
        /// <returns>Returns a collection of doctors matching the search criteria.</returns>
        /// <response code="200">Search results returned successfully.</response>
        /// <response code="400">Bad request - invalid search parameter.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="404">Not Found - no matching doctors.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Search/{Name}")]
        [Authorize]
        public async Task<IActionResult> GetDoctorsByName(string Name, [FromQuery] PaginationParams? paginationParams)
        {
            return Ok(await doctorService.GetDoctorByNameAsync(Name, paginationParams));
        }

        /// <summary>
        /// Retrieves a doctor by their identifier.
        /// </summary>
        /// <remarks>
        /// - Accessible to any authenticated user.
        /// - Service enforces visibility rules for soft-deleted or restricted records.
        /// </remarks>
        /// <param name="Id">Identifier of the doctor to retrieve.</param>
        /// <returns>Returns a <see cref="DoctorDto"/> for the requested doctor.</returns>
        /// <response code="200">Doctor returned successfully.</response>
        /// <response code="400">Bad request - invalid id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="404">Not Found - doctor not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Accessible to authenticated users; consider filtering for production use.
        /// </remarks>
        /// <param name="paginationParams">Optional pagination parameters to limit returned results.</param>
        /// <returns>Returns a collection of <see cref="DoctorDto"/>.</returns>
        /// <response code="200">Doctors returned successfully.</response>
        /// <response code="400">Bad request - invalid query.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllDoctors([FromQuery] PaginationParams? paginationParams)
        {
            return Ok(await doctorService.GetAllDoctorsAsync(paginationParams));
        }

        /// <summary>
        /// Deletes a doctor profile.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: Doctor (self), Admin, Manager.
        /// - Deletion may cascade or coordinate removal of related resources; service enforces integrity rules.
        /// - Returns 204 No Content on success.
        /// </remarks>
        /// <param name="Id">Identifier of the doctor to delete.</param>
        /// <returns>No content (204) when deleted successfully.</returns>
        /// <response code="204">Doctor deleted successfully.</response>
        /// <response code="400">Bad request - invalid id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission to delete this doctor.</response>
        /// <response code="404">Not Found - doctor not found.</response>
        /// <response code="409">Conflict - deletion blocked due to dependent records.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Useful for appointment booking and directory listing.
        /// - Accessible to any authenticated user.
        /// </remarks>
        /// <param name="name">Specialization Name used to filter doctors.</param>
        /// <param name="paginationParams">Optional pagination parameters.</param>
        /// <returns>Returns a collection of <see cref="DoctorDto"/> matching the specialization.</returns>
        /// <response code="200">Doctors returned successfully.</response>
        /// <response code="400">Bad request - invalid id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="404">Not Found - specialization not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("By-SpecializationName/{name}")]
        [Authorize]
        public async Task<IActionResult> GetDoctorsBySpecializationName(string name, [FromQuery] PaginationParams? paginationParams)
        {
            return Ok(await doctorService.GetDoctorBySpecializationNameAsync(name, paginationParams));
        }
    }
}

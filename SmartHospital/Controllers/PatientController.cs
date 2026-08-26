using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Services.Services;
using System.Security.Claims;

namespace SmartHospital.Controllers
{
    /// <summary>
    /// Endpoints to manage patient profiles and retrieve patient data.
    /// </summary>
    /// <remarks>
    /// - Patients may manage their own profile; administrators may manage any patient.
    /// - Deletion is subject to business constraints (outstanding invoices, appointments) enforced by the service.
    /// </remarks>
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService patientService;

        public PatientController(IPatientService patientService)
        {
            this.patientService = patientService;
        }

        /// <summary>
        /// Updates a patient profile.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: Admin and Patient (self).
        /// - The service performs authorization checks using the caller's identity.
        /// - Returns 204 No Content on success.
        /// </remarks>
        /// <param name="patientDto">DTO containing updated patient profile information.</param>
        /// <returns>No content if update succeeds.</returns>
        /// <response code="204">Patient updated successfully.</response>
        /// <response code="400">Bad request - invalid payload.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="404">Not Found - patient not found.</response>
        /// <response code="409">Conflict - update conflict.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpPut]
        [Authorize(Roles = "Admin,Patient")]
        public async Task<IActionResult> UpdatePatient([FromBody] PatientDto patientDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");
            await patientService.UpdatePatientAsync(patientDto, userId, isAdmin);
            return NoContent();
        }

        /// <summary>
        /// Retrieves patient details by identifier.
        /// </summary>
        /// <remarks>
        /// - Authenticated users may call; the service enforces patient-level visibility rules.
        /// </remarks>
        /// <param name="Id">Patient identifier to retrieve.</param>
        /// <returns>Returns a <see cref="PatientDto"/> with profile data.</returns>
        /// <response code="200">Patient returned successfully.</response>
        /// <response code="400">Bad request - invalid id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="404">Not Found - patient not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetPatientById()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctor = await patientService.GetPatientByIdAsync(userId);
            if (doctor == null) return NotFound("Patient Not Found");
            return Ok(doctor);
        }

        /// <summary>
        /// Retrieves all patients (optionally paginated).
        /// </summary>
        /// <remarks>
        /// - Accessible to authenticated users; consider restricting to administrative roles for sensitive datasets.
        /// - Pagination parameters control the returned result set.
        /// </remarks>
        /// <param name="paginationParams">Optional pagination parameters.</param>
        /// <returns>Returns a collection of <see cref="PatientDto"/>.</returns>
        /// <response code="200">Patients returned successfully.</response>
        /// <response code="400">Bad request - invalid query.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("All")]
        [Authorize]
        public async Task<IActionResult> GetAllPatients([FromQuery] PaginationParams? paginationParams)
        {
            var isAdminOrManger = User.IsInRole("Admin") || User.IsInRole("Manager");
            return Ok(await patientService.GetAllPatientsAsync(isAdminOrManger, paginationParams));
        }

        /// <summary>
        /// Deletes a patient record.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: Admin, Manager, Patient (self).
        /// - Deletion only proceeds when there are no blocking constraints such as unpaid invoices; the service enforces these checks.
        /// - Returns 204 No Content on success.
        /// </remarks>
        /// <param name="Id">Identifier of the patient to delete.</param>
        /// <returns>No content when deletion succeeds.</returns>
        /// <response code="204">Patient deleted successfully.</response>
        /// <response code="400">Bad request - invalid id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="404">Not Found - patient not found.</response>
        /// <response code="409">Conflict - deletion blocked due to business constraints.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpDelete]
        [Authorize(Roles = "Admin,Manager,Patient")]
        public async Task<IActionResult> DeletePatient()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdminOrManger = User.IsInRole("Admin") || User.IsInRole("Manager");
            await patientService.DeletePatientAsync(userId, isAdminOrManger);
            return NoContent();
        }
        /// <summary>
        /// Gets all insurance companies available in the system.
        /// </summary>
        /// <remarks>
        /// Requires an authenticated user.
        /// </remarks>
        /// <returns>
        /// A list of insurance companies.
        /// </returns>
        [HttpGet("InsuranceCompanys")]
        [Authorize]
        public async Task<IActionResult> GetAllInsuranceCompanys()
        {
            var InsuranceCompany = await patientService.GetInsuranceCompanysAsync();
            return Ok(InsuranceCompany);
        }
        /// <summary>
        /// Gets all insurance plans that belong to a specific insurance company.
        /// </summary>
        /// <param name="Id">
        /// The identifier of the insurance company.
        /// </param>
        /// <remarks>
        /// Requires an authenticated user.
        /// </remarks>
        /// <returns>
        /// A list of insurance plans for the specified company.
        /// </returns>
        [HttpGet("InsuranceCompany/Plans/{Id}")]
        [Authorize]
        public async Task<IActionResult> GetAllInsuranceCompanyPlans(int Id)
        {
            var InsuranceCompany = await patientService.GetInsurancePlansByCompanyIdAsync(Id);
            return Ok(InsuranceCompany);
        }
        /// <summary>
        /// Assigns an insurance plan to the currently authenticated patient.
        /// </summary>
        /// <param name="assignPatientInsuranceDto">
        /// The insurance assignment data containing the plan and coverage dates.
        /// </param>
        /// <remarks>
        /// This endpoint is restricted to users with the Patient role.
        /// The patient identifier is taken from the authenticated user's claims.
        /// </remarks>
        /// <returns>
        /// A Created response when the insurance is assigned successfully.
        /// </returns>
        [HttpPost("Patient/Insurance")]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> AssignPatientInsurance([FromBody] AssignPatientInsuranceDto assignPatientInsuranceDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await patientService.AssignPatientInsuranceAsync(userId, assignPatientInsuranceDto);
            return Created();
        }
    }
}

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
        /// Returns the signed-in user's patient profile.
        /// </summary>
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
        [HttpGet("All")]
        [Authorize(Roles = "Admin,Manager,Doctor,Pharmacist,LabTechnician")]
        public async Task<IActionResult> GetAllPatients([FromQuery] PaginationParams? paginationParams)
        {
            var isAdminOrManger = User.IsInRole("Admin") || User.IsInRole("Manager");
            return Ok(await patientService.GetAllPatientsAsync(isAdminOrManger, paginationParams));
        }

        /// <summary>
        /// Soft-deletes the signed-in user's patient profile.
        /// </summary>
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

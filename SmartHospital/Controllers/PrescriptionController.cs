using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Services.Services;
using System.Security.Claims;

namespace SmartHospital.Controllers
{
    /// <summary>
    /// Manages prescriptions and the drug catalog used for prescribing and dispensing.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class PrescriptionController : ControllerBase
    {
        private readonly IPrescriptionService prescriptionService;

        public PrescriptionController(IPrescriptionService prescriptionService)
        {
            this.prescriptionService = prescriptionService;
        }

        /// <summary>
        /// Returns the signed-in patient's prescriptions.
        /// </summary>
        [HttpGet("patient")]
        [Authorize(Roles = "Patient,Doctor,Pharmacist")]
        public async Task<IActionResult> GetPatientPrescriptions([FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var prescriptions = await prescriptionService.GetPatientPrescriptionsAsync(userId, paginationParams);
            return Ok(prescriptions);
        }

        /// <summary>
        /// Retrieves detailed information for a specified prescription.
        /// </summary>
        [HttpGet("{prescriptionId}")]
        [Authorize(Roles = "Patient,Doctor,Pharmacist")]
        public async Task<IActionResult> GetPrescriptionDetails(int prescriptionId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var prescription = await prescriptionService.GetPrescriptionDetailsIdAsync(prescriptionId, userId, User.IsInRole("Patient"));
            return Ok(prescription);
        }

        /// <summary>
        /// Creates a new prescription for a patient.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> CreatePrescription([FromBody] PrescriptionRequestDto prescriptionRequest)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var prescriptionDto = await prescriptionService.CreatePrescriptionAsync(prescriptionRequest, userId);
            return CreatedAtAction(nameof(GetPrescriptionDetails), new { prescriptionId = prescriptionDto.Id }, prescriptionDto);
        }

        /// <summary>
        /// Adds a new drug entry to the drug catalog.
        /// </summary>
        [HttpPost("Add-Drug")]
        [Authorize(Roles = "Pharmacist")]
        public async Task<IActionResult> AddDrug(DrugCatalogDto drugCatalogDto)
        {
            await prescriptionService.AddDrug(drugCatalogDto);
            return Created();
        }

        /// <summary>
        /// Retrieves the drug catalog for prescribing and dispensing workflows.
        /// </summary>
        [HttpGet("Drugs")]
        [Authorize(Roles = "Doctor,Pharmacist")]
        public async Task<IActionResult> GetDrugCatalog([FromQuery] PaginationParams? paginationParams)
        {
            var result = await prescriptionService.GetDrugCatalogAsync(paginationParams);
            return Ok(result);
        }
        /// <summary>
        /// Returns a single drug from the catalog.
        /// </summary>
        [HttpGet("Drug/{id}")]
        [Authorize(Roles = "Doctor,Pharmacist,Patient,Manager")]
        public async Task<IActionResult> GetDrugDetailes(int id)
        {
            var result = await prescriptionService.GetDrugDetailes(id);
            return Ok(result);
        }
        /// <summary>
        /// Updates the stock quantity for a specific drug in the catalog.
        /// </summary>
        [HttpPut("Update-stok/{drugId}/{Quantity}")]
        [Authorize(Roles = "Pharmacist")]
        public async Task<IActionResult> UpdateDrug(int drugId, int Quantity)
        {
            await prescriptionService.UpdateStokeQ(drugId, Quantity);
            return NoContent();
        }
        /// <summary>
        /// Dispenses a prescribed drug and updates the stock.
        /// </summary>
        [HttpPut("Dispensed-Drug/{prescriptinId}/{drugId}/{Quantity}")]
        [Authorize(Roles = "Pharmacist")]
        public async Task<IActionResult> DispendPrescription(int prescriptinId, int drugId, int Quantity)
        {
            await prescriptionService.DispensedDrugAsync(prescriptinId, drugId, Quantity);
            return NoContent();
        }
        /// <summary>
        /// Returns prescriptions ready to dispense. Managers get all prescriptions.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Pharmacist,Manager")]
        public async Task<IActionResult> GetAllPrescriptions([FromQuery] PaginationParams? paginationParams)
        {
            var role = User.IsInRole("Manager");
            var prescriptions = await prescriptionService.GetAllPrescriptionsAsync(role,paginationParams);
            return Ok(prescriptions);

        }
    }
}
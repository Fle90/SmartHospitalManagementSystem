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
    /// <remarks>
    /// - Doctors create prescriptions; pharmacists manage the drug catalog and dispense items.
    /// - Prescription creation triggers creation of prescription records and may affect billing.
    /// - Access to prescriptions is restricted by role and ownership; the service enforces these constraints.
    /// </remarks>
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
        /// Retrieves prescriptions for a specific patient.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: Patient, Doctor, Pharmacist.
        /// - Patients may view only their own prescriptions; service enforces access rules.
        /// - Results may be paginated.
        /// </remarks>
        /// <param name="patientId">Identifier of the patient whose prescriptions are requested.</param>
        /// <param name="paginationParams">Optional pagination parameters.</param>
        /// <returns>Returns a collection of <see cref="PrescriptionDto"/> for the patient.</returns>
        /// <response code="200">Prescriptions returned successfully.</response>
        /// <response code="400">Bad request - invalid id or query.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks permission.</response>
        /// <response code="404">Not Found - patient or prescriptions not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Roles allowed: Patient, Doctor, Pharmacist.
        /// - The service enforces that patients may only access prescriptions belonging to them.
        /// </remarks>
        /// <param name="prescriptionId">Identifier of the prescription to retrieve.</param>
        /// <returns>Returns a <see cref="PrescriptionDto"/> with full details and items.</returns>
        /// <response code="200">Prescription returned successfully.</response>
        /// <response code="400">Bad request - invalid id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller not permitted to view prescription.</response>
        /// <response code="404">Not Found - prescription not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("{prescriptionId}")]
        [Authorize(Roles = "Patient,Doctor,Pharmacist")]
        public async Task<IActionResult> GetPrescriptionDetails(int prescriptionId)
        {
            var prescription = await prescriptionService.GetPrescriptionDetailsIdAsync(prescriptionId);
            return Ok(prescription);
        }

        /// <summary>
        /// Creates a new prescription for a patient.
        /// </summary>
        /// <remarks>
        /// - Role required: Doctor.
        /// - The authenticated doctor's id is used as the prescriber; service validates drugs and patient existence.
        /// - Returns 201 Created with the created prescription DTO.
        /// </remarks>
        /// <param name="prescriptionRequest">Prescription request DTO containing patient id and items.</param>
        /// <returns>Returns the created <see cref="PrescriptionDto"/> and Location header.</returns>
        /// <response code="201">Prescription created successfully.</response>
        /// <response code="200">Alternative success semantics.</response>
        /// <response code="400">Bad request - invalid payload.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks Doctor role.</response>
        /// <response code="404">Not Found - referenced patient or drug not found.</response>
        /// <response code="409">Conflict - prescription duplication or business conflict.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Role required: Pharmacist.
        /// - Adding a drug records metadata used for prescribing, dispensing and billing.
        /// </remarks>
        /// <param name="drugCatalogDto">DTO describing the drug catalog entry to add.</param>
        /// <returns>Returns 201 Created when the drug is added.</returns>
        /// <response code="201">Drug catalog entry created successfully.</response>
        /// <response code="400">Bad request - invalid payload.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks Pharmacist role.</response>
        /// <response code="409">Conflict - drug already exists.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Roles allowed: Doctor, Pharmacist.
        /// - Supports optional pagination.
        /// </remarks>
        /// <param name="paginationParams">Optional pagination parameters.</param>
        /// <returns>Returns a collection of <see cref="DrugCatalogDto"/> entries.</returns>
        /// <response code="200">Drug catalog returned successfully.</response>
        /// <response code="400">Bad request - invalid query.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks required role.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Drugs")]
        [Authorize(Roles = "Doctor,Pharmacist")]
        public async Task<IActionResult> GetDrugCatalog([FromQuery] PaginationParams? paginationParams)
        {
            var result = await prescriptionService.GetDrugCatalogAsync(paginationParams);
            return Ok(result);
        }
        /// <summary>
        /// Retrieves the drug catalog for prescribing and dispensing workflows.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: Doctor, Pharmacist.
        /// </remarks>
        /// <param name="id">Identifier of the drug to retrieve details for.</param>
        /// <returns>Returns a <see cref="DrugCatalogDto"/> entries.</returns>
        /// <response code="200">Drug catalog returned successfully.</response>
        /// <response code="400">Bad request - invalid query.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks required role.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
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
        /// <remarks>
        /// - Roles allowed: Pharmacist.
        /// </remarks>
        /// <param name="drugId">Identifier of the drug to update.</param>
        /// <param name="Quantity">New stock quantity to set for the drug.</param>
        /// <returns>Returns 204 No Content when the update is successful.</returns>
        /// <response code="204">Stock quantity updated successfully.</response>
        /// <response code="400">Bad request - invalid query.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks required role.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpPut("Update-stok/{drugId}/{Quantity}")]
        [Authorize(Roles = "Pharmacist")]
        public async Task<IActionResult> UpdateDrug(int drugId, int Quantity)
        {
            await prescriptionService.UpdateStokeQ(drugId, Quantity);
            return NoContent();
        }
        /// <summary>     
        /// Dispensed a specified quantity of a drug for a given prescription, updating inventory and prescription status accordingly.
        /// </summary>
        ///  <remarks>
        /// - Roles allowed: Pharmacist.
        /// </remarks>
        ///  <param name="prescriptinId">Identifier of the prescription for which the drug is being dispensed.</param>
        ///  <param name="drugId">Identifier of the drug being dispensed.</param>
        ///  <param name="Quantity">Quantity of the drug to dispense.</param>
        ///  <returns>Returns 204 No Content when the dispensing operation is successful.</returns>
        ///  <response code="204">Drug dispensed successfully, no content returned. </response>
        /// <response code="400">Bad request - invalid query.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks required role.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpPut("Dispensed-Drug/{prescriptinId}/{drugId}/{Quantity}")]
        [Authorize(Roles = "Pharmacist")]
        public async Task<IActionResult> DispendPrescription(int prescriptinId, int drugId, int Quantity)
        {
            await prescriptionService.DispensedDrugAsync(prescriptinId, drugId, Quantity);
            return NoContent();
        }
        /// <summary>
        /// Retrieves all prescriptions in the system, typically for administrative or inventory management purposes.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: Pharmacist. This endpoint may be used for inventory management, reporting, or administrative oversight. 
        /// </remarks>
        /// - <param name="paginationParams">Optional pagination parameters to control the number of prescriptions returned per page.</param>
        /// / <returns>Returns a collection of <see cref="PrescriptionDto"/> representing all prescriptions in the system.</returns>
        /// / <response code="200">Prescriptions returned successfully.</response>
        /// / <response code="400">Bad request - invalid query.</response>
        /// / <response code="401">Unauthorized - authentication required.</response>
        /// / <response code="403">Forbidden - caller lacks required role.</response>
        /// / <response code="500">Internal Server Error - unexpected error.</response>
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
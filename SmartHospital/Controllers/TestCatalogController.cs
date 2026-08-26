using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;

namespace SmartHospital.Controllers
{
    /// <summary>
    /// Manages test catalog entities and categories used by the laboratory.
    /// </summary>
    /// <remarks>
    /// - Creation, update and deletion are restricted to LabTechnician role.
    /// - Retrieval endpoints are available to clinical roles for ordering and reference.
    /// - Changes to catalog entries may affect billing and historical orders; referential integrity is enforced by the service.
    /// </remarks>
    [Route("api/[controller]")]
    [ApiController]
    public class TestCatalogController : ControllerBase
    {
        private readonly ITestCatalogeService testCatalogeService;
        private readonly IMapper mapper;

        public TestCatalogController(ITestCatalogeService testCatalogeService, IMapper mapper)
        {
            this.testCatalogeService = testCatalogeService;
            this.mapper = mapper;
        }

        /// <summary>
        /// Creates a new test category.
        /// </summary>
        /// <remarks>
        /// - Role required: LabTechnician.
        /// - Category names should be unique; the service performs validation and returns appropriate errors.
        /// </remarks>
        /// <param name="testCategoryDto">Category creation DTO.</param>
        /// <returns>Returns the created category resource with its identifier.</returns>
        /// <response code="201">Category created successfully.</response>
        /// <response code="400">Bad request - invalid payload.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks LabTechnician role.</response>
        /// <response code="404">Not used by this endpoint (included for completeness).</response>
        /// <response code="409">Conflict - category name already exists.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpPost("Category")]
        [Authorize(Roles = "LabTechnician")]
        public async Task<IActionResult> CreateCategory(CreateTestCategoryDto testCategoryDto)
        {
            var cate = await testCatalogeService.CreateCategoryAsync(testCategoryDto);
            return CreatedAtAction(nameof(GetCategory), new { id = cate.Id }, cate);
        }

        /// <summary>
        /// Creates a new test catalog entry.
        /// </summary>
        /// <remarks>
        /// - Role required: LabTechnician.
        /// - The referenced category must exist; service returns NotFound if not.
        /// </remarks>
        /// <param name="testCatalogeDto">Test catalog DTO with name, price and category reference.</param>
        /// <returns>Returns the created test definition.</returns>
        /// <response code="201">Test created successfully.</response>
        /// <response code="400">Bad request - invalid payload.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks LabTechnician role.</response>
        /// <response code="404">Not Found - referenced category does not exist.</response>
        /// <response code="409">Conflict - test conflict.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpPost("Test")]
        [Authorize(Roles = "LabTechnician")]
        public async Task<IActionResult> CreateTestAsync(TestCatalogDto testCatalogeDto)
        {
            var test = await testCatalogeService.CreateTestAsync(testCatalogeDto);
            return CreatedAtAction(nameof(GetTest), new { id = test.Id }, test);
        }

        /// <summary>
        /// Retrieves all test categories.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: LabTechnician, Doctor, Manager.
        /// - Use pagination to manage large result sets.
        /// </remarks>
        /// <param name="paginationParams">Optional pagination parameters.</param>
        /// <returns>Returns a collection of test categories.</returns>
        /// <response code="200">Categories returned successfully.</response>
        /// <response code="400">Bad request - invalid query.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks required role.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet]
        [Authorize(Roles = "LabTechnician,Doctor,Manager")]
        public async Task<IActionResult> GetAllCategories([FromQuery] PaginationParams? paginationParams)
        {
            return Ok(await testCatalogeService.GetAllCategoriesAsync(paginationParams));
        }

        /// <summary>
        /// Retrieves a specific test category by id.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: LabTechnician, Doctor, Manager.
        /// </remarks>
        /// <param name="id">Category identifier.</param>
        /// <returns>Returns the category DTO for the given id.</returns>
        /// <response code="200">Category returned successfully.</response>
        /// <response code="400">Bad request - invalid id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks required role.</response>
        /// <response code="404">Not Found - category not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Category/{id}")]
        [Authorize(Roles = "LabTechnician,Doctor,Manager")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var result = await testCatalogeService.GetCategoryByIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a test definition by its identifier.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: LabTechnician, Doctor, Manager, Patient.
        /// - Returns pricing and metadata used for ordering and billing.
        /// </remarks>
        /// <param name="id">Test identifier.</param>
        /// <returns>Returns the test catalog DTO.</returns>
        /// <response code="200">Test returned successfully.</response>
        /// <response code="400">Bad request - invalid id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks required role.</response>
        /// <response code="404">Not Found - test not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Test/{id}")]
        [Authorize(Roles = "LabTechnician,Doctor,Manager,Patient")]
        public async Task<IActionResult> GetTest(int id)
        {
            var test = await testCatalogeService.GetTestByIdAsync(id);

            return Ok(test);
        }

        /// <summary>
        /// Retrieves tests belonging to a specific category.
        /// </summary>
        /// <remarks>
        /// - Roles allowed: LabTechnician, Doctor, Manager.
        /// - Supports pagination.
        /// </remarks>
        /// <param name="id">Category identifier whose tests are requested.</param>
        /// <param name="paginationParams">Optional pagination parameters.</param>
        /// <returns>Returns collection of tests within the specified category.</returns>
        /// <response code="200">Tests returned successfully.</response>
        /// <response code="400">Bad request - invalid id or query.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks required role.</response>
        /// <response code="404">Not Found - category not found.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpGet("Test/Category/{id}")]
        [Authorize(Roles = "LabTechnician,Doctor,Manager")]
        public async Task<IActionResult> GetTestsByCategory(int id, [FromQuery] PaginationParams? paginationParams)
        {
            var test = await testCatalogeService.GetTestsByCategoryAsync(id, paginationParams);

            return Ok(test);
        }

        /// <summary>
        /// Updates an existing test definition.
        /// </summary>
        /// <remarks>
        /// - Role required: LabTechnician.
        /// - Service validates existence and business constraints; returns NoContent on successful update.
        /// </remarks>
        /// <param name="testCatalogeDto">DTO containing updated test data.</param>
        /// <returns>No content (204) on success.</returns>
        /// <response code="204">Update successful.</response>
        /// <response code="400">Bad request - invalid payload.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks LabTechnician role.</response>
        /// <response code="404">Not Found - test not found.</response>
        /// <response code="409">Conflict - update violates business constraints.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpPut]
        [Authorize(Roles = "LabTechnician")]
        public async Task<IActionResult> UpdateTest(TestCatalogDto testCatalogeDto)
        {
            await testCatalogeService.UpdateTestCatelogAsync(testCatalogeDto);
            return NoContent();
        }

        /// <summary>
        /// Deletes a test from the catalog.
        /// </summary>
        /// <remarks>
        /// - Role required: LabTechnician.
        /// - Deletion is prevented if the test is referenced by historical orders; the service returns an error in such cases.
        /// </remarks>
        /// <param name="id">Identifier of the test to delete.</param>
        /// <returns>No content (204) on successful deletion.</returns>
        /// <response code="204">Delete successful.</response>
        /// <response code="400">Bad request - invalid id.</response>
        /// <response code="401">Unauthorized - authentication required.</response>
        /// <response code="403">Forbidden - caller lacks LabTechnician role.</response>
        /// <response code="404">Not Found - test not found.</response>
        /// <response code="409">Conflict - cannot delete due to existing references.</response>
        /// <response code="500">Internal Server Error - unexpected error.</response>
        [HttpDelete("{id}")]
        [Authorize(Roles = "LabTechnician")]
        public async Task<IActionResult> DeleteTest(int id)
        {
            await testCatalogeService.DeleteTestCatalogAsync(id);
            return NoContent();
        }
    }
}

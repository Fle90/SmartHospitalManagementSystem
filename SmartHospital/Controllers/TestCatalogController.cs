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
        [HttpGet]
        [Authorize(Roles = "LabTechnician,Doctor,Manager")]
        public async Task<IActionResult> GetAllCategories([FromQuery] PaginationParams? paginationParams)
        {
            return Ok(await testCatalogeService.GetAllCategoriesAsync(paginationParams));
        }

        /// <summary>
        /// Retrieves a specific test category by id.
        /// </summary>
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
        [HttpDelete("{id}")]
        [Authorize(Roles = "LabTechnician")]
        public async Task<IActionResult> DeleteTest(int id)
        {
            await testCatalogeService.DeleteTestCatalogAsync(id);
            return NoContent();
        }
    }
}

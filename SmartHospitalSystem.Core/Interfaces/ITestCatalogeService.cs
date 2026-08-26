using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface ITestCatalogeService
    {
        Task<TestCategoryDto> GetCategoryByIdAsync(int id);
        Task<TestCategoryDto> CreateCategoryAsync(CreateTestCategoryDto testCategoryDto);
        Task<PaginationResult<TestCategoryDto>> GetAllCategoriesAsync(PaginationParams? paginationParams);

        Task<TestCatalogDto> CreateTestAsync(TestCatalogDto testCatalogeDto);
        Task<PaginationResult<TestCatalogDto>> GetTestsByCategoryAsync(int catagoryId,PaginationParams? paginationParams);
        Task<TestCatalogDto> GetTestByIdAsync(int testId);
        Task UpdateTestCatelogAsync(TestCatalogDto testCatalogeDto);
        Task DeleteTestCatalogAsync(int Id);



    }
}

using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace SmartHospitalSystem.Services.Services
{
    public class TestCatalogService:ITestCatalogeService
    {
        private readonly IRepository<TestCatalog> catalogRepo;
        private readonly IRepository<TestCategory> categoryRepo;
        private readonly IMapper mapper;

        public TestCatalogService(IRepository<TestCatalog> catalogRepo,IRepository<TestCategory> categoryRepo,IMapper mapper) 
        {
            this.catalogRepo = catalogRepo;
            this.categoryRepo = categoryRepo;
            this.mapper = mapper;
        }

        public async Task<TestCategoryDto> GetCategoryByIdAsync(int id)
        {
            var cate = await categoryRepo.GetByIdAsync(C => C.Id == id,q => q.Include(c => c.TestCatalogs));
            if (cate == null) throw new KeyNotFoundException("Category Not Found");
            return mapper.Map<TestCategoryDto>(cate);
        }

        public  async Task<TestCategoryDto> CreateCategoryAsync(CreateTestCategoryDto testCategoryDto)
        {
            var category = mapper.Map<TestCategory>(testCategoryDto);
            await categoryRepo.AddAsync(category);
            await categoryRepo.SaveAsync();
            return mapper.Map<TestCategoryDto>(category);
        }
        public async Task<TestCatalogDto> CreateTestAsync(TestCatalogDto testCatalogeDto)
        {
            var test = mapper.Map<TestCatalog>(testCatalogeDto);
            var testCate = await categoryRepo.GetByIdAsync(C => C.Id == testCatalogeDto.TestCategoryId);
            if (testCate == null) throw new KeyNotFoundException("Category Not Found");
            await catalogRepo.AddAsync(test);
            await catalogRepo.SaveAsync();
            return mapper.Map<TestCatalogDto>(test);
        }

        public async Task<PaginationResult<TestCategoryDto>> GetAllCategoriesAsync(PaginationParams? paginationParams)
        {
            var categorys =  await categoryRepo.GetAllAsync(includeFunc: q => q.Include(c => c.TestCatalogs), paginationParams: paginationParams);
            return new PaginationResult<TestCategoryDto>
            {
                Data = mapper.Map<IEnumerable<TestCategoryDto>>(categorys.Data),
                TotalCount = categorys.TotalCount,
                PageNumber = categorys.PageNumber,
                PageSize = categorys.PageSize
            };
        }

        public async Task<TestCatalogDto> GetTestByIdAsync(int testId)
        {
            var test = await catalogRepo.GetByIdAsync(
                T => T.Id == testId,
                q => q.Include(t => t.TestCategory)
                );
            if(test == null) throw new KeyNotFoundException("Test Not Found"); 
            return mapper.Map<TestCatalogDto>(test);
        }

        public async Task<PaginationResult<TestCatalogDto>> GetTestsByCategoryAsync(int catagoryId,PaginationParams? paginationParams)
        {
            var catagory = await categoryRepo.GetByIdAsync(C => C.Id == catagoryId);
            if (catagory == null) throw new KeyNotFoundException("Category Not Found");
            var tests = await catalogRepo.GetAllAsync(
                T => T.TestCategoryId == catagoryId,
                paginationParams,
                q => q.Include(T => T.TestCategory)
                );

            return new PaginationResult<TestCatalogDto>
            {
                Data = mapper.Map<IEnumerable<TestCatalogDto>>(tests.Data),
                TotalCount = tests.TotalCount,
                PageNumber = tests.PageNumber,
                PageSize = tests.PageSize
            }; 
        }
        public async Task UpdateTestCatelogAsync(TestCatalogDto testCatalogeDto)
        {
            var testToUpdate = await catalogRepo.GetByIdAsync(t => t.Id == testCatalogeDto.Id);
            if (testToUpdate == null) throw new KeyNotFoundException("Test Not Found");
            testToUpdate.Duration = testCatalogeDto.Duration;
            testToUpdate.Price = testCatalogeDto.Price;
            testToUpdate.Name = testCatalogeDto.Name;
            testToUpdate.Description = testCatalogeDto.Description;
            await catalogRepo.UpdateAsync(testToUpdate);
            await catalogRepo.SaveAsync();
        }
        public async Task DeleteTestCatalogAsync(int Id)
        {
            var test = await catalogRepo.GetByIdAsync(T =>  T.Id == Id);
            if (test == null) throw new KeyNotFoundException("Test Not Found");
            await catalogRepo.DeleteAsync(test);
            await catalogRepo.SaveAsync();
        }
    }
}

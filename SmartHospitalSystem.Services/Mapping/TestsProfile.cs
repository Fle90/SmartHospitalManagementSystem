using AutoMapper;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Services.Mapping
{
    public class TestsProfile:Profile
    {
        public TestsProfile() 
        {
            CreateMap<TestOrder, TestOrderDto>();

            CreateMap<TestResult, TestResultDto>();

            CreateMap<TestResultUploadDto , TestResult>().ForMember(
                dest => dest.Id, opt => opt.Ignore());
            CreateMap<TestResult , TestResultUploadDto>();


            CreateMap<TestOrderRequestDto, TestOrder>().ForMember(
                dest => dest.Id, opt => opt.Ignore());
            CreateMap<TestOrder, TestOrderRequestDto>();





            CreateMap<TestCatalogDto, TestCatalog>().ForMember(
                dest => dest.Id, opt => opt.Ignore()); 
            CreateMap<TestCatalog, TestCatalogDto>();

            CreateMap<CreateTestCategoryDto, TestCategory>().ForMember(
                dest => dest.Id,opt => opt.Ignore());
            CreateMap<TestCategory, CreateTestCategoryDto>();
            CreateMap<TestCategory, TestCategoryDto>()
            .ForMember(
                dest => dest.Tests,
                opt => opt.MapFrom(src => src.TestCatalogs)
            );
        }

    }
}

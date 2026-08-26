using AutoMapper;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Services.Mapping
{
    public class PatientProfile : Profile
    {
        public PatientProfile()
        {
            CreateMap<Patient, PatientDto>();

            CreateMap<InsuranceCompany, InsuranceCompanyDto>();

                CreateMap<InsurancePlan, InsurancePlanDto>().ForMember(dest => dest.InsuranceCompanyName,opt => opt.MapFrom(src => src.InsuranceCompany.Name));

        }
    }
}
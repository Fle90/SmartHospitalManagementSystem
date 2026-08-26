using AutoMapper;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Services.Mapping
{
    public class AuthProfile:Profile
    {
        public AuthProfile()
        {
            // CreateMap<Source, Destination>();
            CreateMap<RegisterDoctorDto, Doctor>().ForMember(dest => dest.SpecializationId, opt => opt.MapFrom(src => src.SpecialtyID));
            CreateMap<ApplicationUser,UserDto>()
                .ForMember(dest => dest.PatientInfo, opt => opt.MapFrom(src => src.PatientProfile))
                .ForMember(dest => dest.DoctorInfo, opt => opt.MapFrom(src => src.DoctorProfile)); 


            CreateMap<RegisterPatientDto, Patient>().ForMember(dest => dest.DateOfBirth,opt => opt.MapFrom(src=> src.DateOfBirth));
        }


    }
}

using AutoMapper;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Services.Mapping
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            // CreateMap<Source, Destination>();

            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest=> dest.Specialty , opt => opt.MapFrom(src=> src.Specialization.Name));
            CreateMap<Specialization, SpecializationDto>().ForMember(
                dest=>dest.DoctorName, opt=> opt.MapFrom(src=> src.Doctors.Select(d=> $"{d.FirstName} {d.LastName}"))
                ).ForMember(dest => dest.DoctorCount, opt => opt.MapFrom(src => src.Doctors.Count));
            CreateMap<DoctorSchedule, DoctorScheduleDto>();

            //CreateMap<DoctorDto, Doctor>();
        }
    }
}

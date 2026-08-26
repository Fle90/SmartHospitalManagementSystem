using AutoMapper;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Services.Mapping
{
    public class PrescriptionProfile: Profile
    {
        public PrescriptionProfile()
        {
            CreateMap<DrugCatalogDto, DrugCatalog>().ForMember(dest => dest.Id ,opt=> opt.Ignore());

            CreateMap<DrugCatalog, DrugCatalogDto>();
            CreateMap<PrescriptionItem, PrescriptionItemDto>().ReverseMap();
            CreateMap<Prescription, PrescriptionDto>().ForMember(
                dest => dest.PatientName,opt => opt.MapFrom(src => $"{src.Patient.FirstName} {src.Patient.LastName}")
                ).ForMember(
                dest => dest.DoctorName, opt => opt.MapFrom(src => $"{src.Doctor.FirstName} {src.Doctor.LastName}")
                ); ;
        }
    }
}

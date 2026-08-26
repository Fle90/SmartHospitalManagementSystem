using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface IDoctorService
    {
        Task UpdateDoctorAsync(UpdateDoctorDto doctor,string userId);

        Task DeleteDoctorAsync(string userId);


        Task<PaginationResult<DoctorDto>> GetAllDoctorsAsync(PaginationParams? paginationParams);
        Task<DoctorDto> GetDoctorByIdAsync(string userId);

        Task<PaginationResult<DoctorDto>> GetDoctorByNameAsync(string Name, PaginationParams? paginationParams);

        Task<PaginationResult<DoctorDto>> GetDoctorBySpecialization(int Id, PaginationParams? paginationParams);

        Task<PaginationResult<SpecializationDto>> GetSpecializationsAsync(PaginationParams? paginationParams);
        Task<PaginationResult<DoctorDto>> GetDoctorBySpecializationNameAsync(string Name, PaginationParams? paginationParams);

    }
}

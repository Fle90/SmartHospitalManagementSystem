
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Core.Models.Enums;
using SmartHospitalSystem.Infrastructure.ApplicationDbContext;
using SmartHospitalSystem.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Net;
using System.Numerics;
using System.Text;

namespace SmartHospitalSystem.Services.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IRepository<Specialization> specRepo;
        private readonly IRepository<Doctor> doctorRepository;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly HospitalDbContext context;
        private readonly IMapper mapper;

        public DoctorService(IRepository<Specialization> SpecRepo,IRepository<Doctor> doctorRepository, UserManager<ApplicationUser> userManager, HospitalDbContext context,IMapper mapper)
        {
            specRepo = SpecRepo;
            this.doctorRepository = doctorRepository;
            this.userManager = userManager;
            this.context = context;
            this.mapper = mapper;
        }
        public async Task DeleteDoctorAsync(string userId)
        {

            
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var user =  await userManager.Users.Include(U=> U.DoctorProfile).FirstOrDefaultAsync(U => U.Id == userId);

                if (user == null) throw new KeyNotFoundException("Doctor Not Found");
                if(user.DoctorProfile == null) throw new KeyNotFoundException("Doctor Not Found");


                Doctor doctor = await doctorRepository.GetByIdAsync(
                    d => d.Id == user.DoctorProfile.Id,
                    q => q.Include(d => d.User)
                    );


                await doctorRepository.DeleteAsync(doctor);
                await doctorRepository.SaveAsync();

                var userResult = await userManager.DeleteAsync(doctor.User);
                if (!userResult.Succeeded)
                {
                    throw new InvalidOperationException("Failed to delete associated user");
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
            
        }

        public async Task<PaginationResult<DoctorDto>> GetAllDoctorsAsync(PaginationParams? paginationParams)
        {
            var doctors = await doctorRepository.GetAllAsync(
                includeFunc:q => q.Include(d => d.Specialization),
                paginationParams: paginationParams
                );
            var pagedDoctors = new PaginationResult<DoctorDto>()
            {
                PageSize = doctors.PageSize,
                PageNumber = doctors.PageNumber,
                TotalCount = doctors.TotalCount,
                Data = mapper.Map<IEnumerable<DoctorDto>>(doctors.Data)
            };
            return pagedDoctors;
        }

        public async Task<DoctorDto> GetDoctorByIdAsync(string userId)
        {
            var user = await userManager.Users.Include(U => U.DoctorProfile).FirstOrDefaultAsync(U => U.Id == userId);

            if (user == null) throw new KeyNotFoundException("Doctor Not Found");
            if (user.DoctorProfile == null) throw new KeyNotFoundException("Doctor Not Found");
            var doctor = await doctorRepository.GetByIdAsync(
                   d => d.Id == user.DoctorProfile.Id,
                   q => q.Include(d => d.User).Include(d => d.Specialization)
               );
            return mapper.Map<DoctorDto>(doctor);
        }

        public async Task<PaginationResult<DoctorDto>> GetDoctorByNameAsync(string Name, PaginationParams? paginationParams)
        {
            var parts = Name.Split(" ", StringSplitOptions.RemoveEmptyEntries);

            var doctors = await doctorRepository.GetAllAsync(
                d =>
             (parts.Length == 1 && (d.FirstName.Contains(parts[0]) || d.LastName.Contains(parts[0])))
             ||
             (parts.Length > 1 && d.FirstName.Contains(parts[0]) && d.LastName.Contains(parts[1])),
                paginationParams,
                            q => q.Include(d => d.Specialization)
                );
            var pagedDoctors = new PaginationResult<DoctorDto>()
            {
                PageSize = doctors.PageSize,
                PageNumber = doctors.PageNumber,
                TotalCount = doctors.TotalCount,
                Data = mapper.Map<IEnumerable<DoctorDto>>(doctors.Data)
            };
            return pagedDoctors;
        }

        public async Task<PaginationResult<DoctorDto>> GetDoctorBySpecialization(int Id, PaginationParams? paginationParams)
        {
            var doctors = await doctorRepository.GetAllAsync(
                    d => d.SpecializationId == Id,
                    paginationParams,
                    q => q.Include(d => d.Specialization)
                    );
            var pagedDoctors = new PaginationResult<DoctorDto>()
            {
                PageSize = doctors.PageSize,
                PageNumber = doctors.PageNumber,
                TotalCount = doctors.TotalCount,
                Data = mapper.Map<IEnumerable<DoctorDto>>(doctors.Data)
            };
            return pagedDoctors;
        }

        public async Task<PaginationResult<DoctorDto>> GetDoctorBySpecializationNameAsync(string Name, PaginationParams? paginationParams)
        {
            var doctors = await doctorRepository.GetAllAsync(
              d => d.Specialization.Name == Name,
              paginationParams,
              q => q.Include(d => d.Specialization)
              );
            var pagedDoctors = new PaginationResult<DoctorDto>()
            {
                PageSize = doctors.PageSize,
                PageNumber = doctors.PageNumber,
                TotalCount = doctors.TotalCount,
                Data = mapper.Map<IEnumerable<DoctorDto>>(doctors.Data)
            };
            return pagedDoctors;
        }

        public async Task<PaginationResult<SpecializationDto>> GetSpecializationsAsync(PaginationParams? paginationParams)
        {
            var specializations = await specRepo.GetAllAsync(
                includeFunc: q => q.Include(s => s.Doctors),
                paginationParams: paginationParams
                );
            var pagedSpecializations = new PaginationResult<SpecializationDto>()
            {
                PageSize = specializations.PageSize,
                PageNumber = specializations.PageNumber,
                TotalCount = specializations.TotalCount,
                Data = mapper.Map<IEnumerable<SpecializationDto>>(specializations.Data)
            };
            return pagedSpecializations;
        }

        public async Task UpdateDoctorAsync(UpdateDoctorDto doctor,string userId)
        {
            var user = await userManager.Users.Include(U => U.DoctorProfile).FirstOrDefaultAsync(U => U.Id == userId);

            if (user == null) throw new KeyNotFoundException("Doctor Not Found");
            if (user.DoctorProfile == null) throw new KeyNotFoundException("Doctor Not Found");
            var doctorToUpdate = await doctorRepository.GetByIdAsync(
                   d => d.Id == user.DoctorProfile.Id,
                   q => q.Include(d => d.User)
               );

            
            
            doctorToUpdate.FirstName = doctor.FirstName;
            doctorToUpdate.LastName = doctor.LastName;
            doctorToUpdate.Gender = doctor.Gender;
            doctorToUpdate.Address = doctor.Address;
            doctorToUpdate.PhoneNumber = doctor.PhoneNumber;
            if (doctor.SpecialtyId > 0)
            {
                var sp = await specRepo.GetByIdAsync(S => S.Id == doctor.SpecialtyId);
                if (sp != null)
                {
                    
                    doctorToUpdate.SpecializationId = doctor.SpecialtyId;
                    doctorToUpdate.Specialization = sp;
                }
            }

            await doctorRepository.UpdateAsync(doctorToUpdate);
            await doctorRepository.SaveAsync();
        }
    }
}

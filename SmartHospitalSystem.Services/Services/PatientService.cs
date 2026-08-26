using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Infrastructure.ApplicationDbContext;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;

namespace SmartHospitalSystem.Services.Services
{
    public class PatientService : IPatientService
    {
        private readonly IRepository<InsuranceCompany> insCopmRepo;
        private readonly IRepository<InsurancePlan> insPlaRepo;
        private readonly IRepository<PatientInsurance> patInsRepo;
        private readonly IRepository<Patient> patientRepository;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly HospitalDbContext context;
        private readonly IMapper mapper;

        public PatientService(IRepository<InsuranceCompany> InsCopmRepo,IRepository<InsurancePlan> InsPlaRepo,IRepository<PatientInsurance> PatInsRepo,IRepository<Patient> patientRepository, UserManager<ApplicationUser> userManager, HospitalDbContext context, IMapper mapper)
        {
            insCopmRepo = InsCopmRepo;
            insPlaRepo = InsPlaRepo;
            patInsRepo = PatInsRepo;
            this.patientRepository = patientRepository;
            this.userManager = userManager;
            this.context = context;
            this.mapper = mapper;
        }



        public async Task DeletePatientAsync(string userID, bool IsAdminOrManager)
        {
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var patientProfile = await userManager.Users.Include(U => U.PatientProfile).FirstOrDefaultAsync(U => U.Id == userID);
                if (patientProfile == null) throw new KeyNotFoundException("Patient not found");
                var patient = await patientRepository.GetByIdAsync(p => p.Id == patientProfile.PatientProfile.Id, q => q.Include(p => p.User));

                if (patient == null) throw new KeyNotFoundException("Patient not found");

                if (!IsAdminOrManager && patient.UserId != userID) throw new UnauthorizedAccessException("Access denied");


                patient.IsDeleted = true;
                patient.User.IsActive = false;
                await patientRepository.SaveAsync();




                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<PaginationResult<PatientDto>> GetAllPatientsAsync(bool isAdminOrManger,PaginationParams? paginationParams)
        {
            if (isAdminOrManger)
            {
                var allPatients = await patientRepository.GetAllAsync(includeFunc: q => q.IgnoreQueryFilters(),paginationParams: paginationParams);
                var paginationResultAllPatients = new PaginationResult<PatientDto>
                {
                    Data = mapper.Map<IEnumerable<PatientDto>>(allPatients.Data),
                    TotalCount = allPatients.TotalCount,
                    PageNumber = allPatients.PageNumber,
                    PageSize = allPatients.PageSize
                };
                return paginationResultAllPatients;
            }
            var patients = await patientRepository.GetAllAsync(paginationParams: paginationParams);
            var paginationResult = new PaginationResult<PatientDto>
            {
                Data = mapper.Map<IEnumerable<PatientDto>>(patients.Data),
                TotalCount = patients.TotalCount,
                PageNumber = patients.PageNumber,
                PageSize = patients.PageSize
            };
            return paginationResult;
        }

        public async Task UpdatePatientAsync(PatientDto patient, string userID,bool IsAdmin)
        {
            var patientProfile = await userManager.Users.Include(U => U.PatientProfile).FirstOrDefaultAsync(U => U.Id == userID);
            if (patientProfile == null) throw new KeyNotFoundException("Patient not found");
            var patientToUpdate = await patientRepository.GetByIdAsync(p => p.Id == patientProfile.PatientProfile.Id);
            if (patientToUpdate == null) throw new KeyNotFoundException("Patient not found");

            if (!IsAdmin && patientToUpdate.UserId != userID) throw new UnauthorizedAccessException("Access denied");

            patientToUpdate.FirstName = patient.FirstName;
            patientToUpdate.LastName = patient.LastName;
            patientToUpdate.PhoneNumber = patient.PhoneNumber;
            patientToUpdate.Address = patient.Address;
            patientToUpdate.DateOfBirth = patient.DateOfBirth;

            await patientRepository.UpdateAsync(patientToUpdate);
            await patientRepository.SaveAsync();
        }

        public async Task<PatientDto> GetPatientByIdAsync(string userID)
        {
            var patientProfile = await userManager.Users.Include(U => U.PatientProfile).FirstOrDefaultAsync(U => U.Id == userID);
            if (patientProfile == null) throw new KeyNotFoundException("Patient not found");
            var patient = await patientRepository.GetByIdAsync(p => p.Id == patientProfile.PatientProfile.Id);
            if (patient == null) throw new KeyNotFoundException("Patient not found");
            var patientDto = mapper.Map<PatientDto>(patient);
            return patientDto;
        }

        public async Task<IEnumerable<InsuranceCompanyDto>> GetInsuranceCompanysAsync()
        {
            var insuranceCompanys = await insCopmRepo.GetAllAsync();
            return mapper.Map<IEnumerable<InsuranceCompanyDto>>(insuranceCompanys.Data);
        }

        public async Task<IEnumerable<InsurancePlanDto>> GetInsurancePlansByCompanyIdAsync(int insuranceCompanyId)
        {
            var insurancePlans = await insPlaRepo.GetAllAsync(p => p.InsuranceCompanyId == insuranceCompanyId,includeFunc:q => q.Include(I => I.InsuranceCompany));
            return mapper.Map<IEnumerable<InsurancePlanDto>>(insurancePlans.Data);
        }

        public async Task AssignPatientInsuranceAsync(string UserId,AssignPatientInsuranceDto assignPatientInsurance)
        {
            var user = await userManager.Users.Include(U => U.PatientProfile).FirstOrDefaultAsync(U => U.Id == UserId);
            if (user == null || user?.PatientProfile == null) throw new KeyNotFoundException("Patient not found");
            var patientInsurance = new PatientInsurance
            {
                PatientId = user.PatientProfile.Id,
                InsurancePlanId = assignPatientInsurance.InsurancePlanId,
                StartDate = assignPatientInsurance.StartDate,
                EndDate = assignPatientInsurance.EndDate
            };
            await patInsRepo.AddAsync(patientInsurance);
            await patInsRepo.SaveAsync();
        }
    }
}
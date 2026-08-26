using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Infrastructure.ApplicationDbContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Services.Services
{
    public class DoctorScheduleService : IDoctorScheduleService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IRepository<DoctorSchedule> doctorSchRepo;
        private readonly IMapper mapper;

        public DoctorScheduleService(UserManager<ApplicationUser> userManager,IRepository<DoctorSchedule> doctorSchRepo,IMapper mapper)
        {
            this.userManager = userManager;
            this.doctorSchRepo = doctorSchRepo;
            this.mapper = mapper;
        }

        public async Task AddOrUpdateScheduleAsync(
            string userId,
            List<DoctorScheduleDto> schedules)
        {
            var user = await userManager.Users.Include(U => U.DoctorProfile).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user?.DoctorProfile == null) throw new KeyNotFoundException("Doctor not found");
            var existing = await doctorSchRepo.GetAllAsync(s => s.DoctorId == user.DoctorProfile.Id);

            await doctorSchRepo.DeleteRangeAsync(existing.Data);

            var newSchedules = schedules.Select(s => new DoctorSchedule
            {
                DoctorId = user.DoctorProfile.Id,
                DayOfWeek = s.DayOfWeek,
                StartTime = s.StartTime,
                EndTime = s.EndTime
            });

            await doctorSchRepo.AddRangeAsync(newSchedules);
            await doctorSchRepo.SaveAsync();
        }


        public async Task<List<DoctorScheduleDto>> GetDoctorScheduleAsync(int doctorId)
        {
            var sch = await doctorSchRepo.GetAllAsync(
                    s => s.DoctorId == doctorId
                );

            return mapper.Map<List<DoctorScheduleDto>>(sch.Data);
        }

        public async Task<List<DoctorScheduleDto>> GetDoctorSchedulesAsync(string userId)
        {
            var user = await userManager.Users.Include(U => U.DoctorProfile).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user?.DoctorProfile == null) throw new KeyNotFoundException("Doctor not found");
            var sch = await doctorSchRepo.GetAllAsync(
                    s => s.DoctorId == user.DoctorProfile.Id
                );

            return mapper.Map<List<DoctorScheduleDto>>(sch.Data);
        }
    }

}

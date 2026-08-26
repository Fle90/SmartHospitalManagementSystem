using SmartHospitalSystem.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface IDoctorScheduleService
    {
        Task AddOrUpdateScheduleAsync(string userId,
        List<DoctorScheduleDto> schedules);
        Task<List<DoctorScheduleDto>> GetDoctorScheduleAsync(int doctorId);
        Task<List<DoctorScheduleDto>> GetDoctorSchedulesAsync(string userId);
    }
}

using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface IAppointmentService
    {
        Task<AppointmentDto> BookAppointmentAsync(
            int doctorId,
            DateTime? preferredDateTime,string userId);
        Task CancelAppointmentAsync(int appointmentId,string userId);
        Task CompleteAppointmentAsync(int appointmentId,string userId, AppointmentNoteDto appointmentNoteDto);

        Task<int> GetAppointmentCountAsync();

         Task<PaginationResult<AppointmentDto>> GetAllAppointmentsAsync(PaginationParams? paginationParams);
        Task<PaginationResult<AppointmentDto>> GetAllCompletedAppointmentsAsync(PaginationParams? paginationParams);
        Task<PaginationResult<AppointmentDto>> GetAllCanceledAppointmentsAsync(PaginationParams? paginationParams);

        Task<PaginationResult<AppointmentDto>> GetAllDoctorAppointmentsAsync(string userId, PaginationParams? paginationParams);
        Task<PaginationResult<AppointmentDto>> GetAllPatientAppointmentsAsync(string userId ,PaginationParams? paginationParams);
        Task<PaginationResult<AppointmentDto>> GetAllCompletedPatientAppointmentsAsync(string userId, PaginationParams? paginationParams);
        Task<PaginationResult<AppointmentDto>> GetAllCanceledPatientAppointmentsAsync( string userId, PaginationParams? paginationParams);
        public Task<MedicalRecordViewDto> GetPatientAppointmentsMedicalViewAsync(string userId, int patientId);
        Task CancelExpiredAppointmentsAsync();
    }
}

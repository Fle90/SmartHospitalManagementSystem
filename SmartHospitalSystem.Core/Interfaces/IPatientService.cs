using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface IPatientService
    {
        Task UpdatePatientAsync(PatientDto patient,string userID, bool IsAdmin);

        Task DeletePatientAsync(string userID, bool IsAdminOrManager);


        Task<PaginationResult<PatientDto>> GetAllPatientsAsync(bool isAdminOrManger,PaginationParams? paginationParams);
        Task<PatientDto> GetPatientByIdAsync(string userID);
        Task<IEnumerable<InsuranceCompanyDto>> GetInsuranceCompanysAsync();
        Task<IEnumerable<InsurancePlanDto>> GetInsurancePlansByCompanyIdAsync(int insuranceCompanyId);
        Task AssignPatientInsuranceAsync(string UserId,AssignPatientInsuranceDto assignPatientInsurance);

    }
}

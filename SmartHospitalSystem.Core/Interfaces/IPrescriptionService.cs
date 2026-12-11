using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface IPrescriptionService
    {
        Task<PrescriptionDto> CreatePrescriptionAsync(PrescriptionRequestDto prescriptionRequest, string userId);
        Task<PaginationResult<PrescriptionDto>> GetPatientPrescriptionsAsync(string userId,PaginationParams? paginationParams);
        Task<PrescriptionDto> GetPrescriptionDetailsIdAsync(int prescriptionId, string userId, bool isPatient);
        Task<PaginationResult<DrugCatalogDto>> GetDrugCatalogAsync(PaginationParams? paginationParams);
        Task AddDrug(DrugCatalogDto drug);
        Task DispensedDrugAsync(int PrescriptionId,int DugId,int Quantity);
        Task UpdateStokeQ(int drugId, int quantity);
        Task<DrugCatalogDto> GetDrugDetailes(int drugId);
        Task<PaginationResult<PrescriptionDto>> GetAllPrescriptionsAsync(bool isManager ,PaginationParams? paginationParams);
    }
}

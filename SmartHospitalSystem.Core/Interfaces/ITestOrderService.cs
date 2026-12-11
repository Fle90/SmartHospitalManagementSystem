using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface ITestOrderService
    {
        Task<TestOrderResponseDto> PlaceNewOrderAsync(TestOrderRequestDto testOrderRequestDto);

        Task<PaginationResult<TestOrderDto>> GetPatientOrdersAsync(string userId,PaginationParams? paginationParams);
        Task<PaginationResult<TestOrderDto>> GetDoctorOrdersAsync(string userId, PaginationParams? paginationParams);

        Task<TestResult> UploadTestResultAsync(string userId,TestResultUploadDto testResultDto);
        Task<TestResultDto> GetTestResultByOrderIdAsync(int testOrderId, string userId, bool isPatient);
        Task<TestOrderDto> GetOrderByIdAsync(int OrderId, string userId, bool isPatient);
        Task<TestResultDto> GetTestResultByIdAsync(int testResultId, string userId, bool isPatient);
        Task<PaginationResult<TestOrderDto>> GetAllOrdersAsync(bool isManager ,PaginationParams? paginationParams);
        Task<PaginationResult<TestOrderDto>> GetAppointmentOrdersAsync(int id, string userId, bool isPatient, PaginationParams? paginationParams);


    }
}

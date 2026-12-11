using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Core.Models.Enums;
using SmartHospitalSystem.Infrastructure.ApplicationDbContext;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SmartHospitalSystem.Services.Services
{
    public class TestOrderService : ITestOrderService
    {
        private readonly HospitalDbContext context;
        private readonly IInvoiceService invoiceService;
        private readonly IRepository<Invoice> invoiceRepo;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IFileStorageService storageService;
        private readonly IMapper mapper;
        private readonly IRepository<TestOrder> orderRepo;
        private readonly IRepository<TestResult> resultRepo;
        private readonly IRepository<TestCatalog> catalogRepo;
        private readonly IRepository<Appointment> appRepo;
        private readonly INotificationService notificationService;


        public TestOrderService(INotificationService notificationService, HospitalDbContext context, IInvoiceService invoiceService, IRepository<Appointment> appRepo,IRepository<Invoice> invoiceRepo, UserManager<ApplicationUser> userManager,IFileStorageService storageService,IMapper mapper , IRepository<TestOrder> orderRepo, IRepository<TestResult> resultRepo,IRepository<TestCatalog> catalogRepo)
        {
            this.context = context;
            this.invoiceService = invoiceService;
            this.invoiceRepo = invoiceRepo;
            this.userManager = userManager;
            this.storageService = storageService;
            this.mapper = mapper;
            this.orderRepo = orderRepo;
            this.resultRepo = resultRepo;
            this.catalogRepo = catalogRepo;
            this.appRepo = appRepo;
            this.notificationService = notificationService;
        }


        public async Task<PaginationResult<TestOrderDto>> GetDoctorOrdersAsync(string userId,PaginationParams? paginationParams)
        {


                var user = await userManager.Users.Include(U => U.DoctorProfile).FirstOrDefaultAsync(U => U.Id == userId);
                if (user?.DoctorProfile == null || user?.DoctorProfile?.Id == null )
                    throw new KeyNotFoundException("Doctor not found");

            
            var dOrders = await orderRepo.GetAllAsync(
                O => O.DoctorId == user.DoctorProfile.Id,
                paginationParams,
                q => q.Include(O => O.Doctor)
                       .Include(O => O.Patient)
                       .Include(O => O.Appointment),
                       orderBy: A => A.OrderByDescending(a => a.Id)
                );
            return new PaginationResult<TestOrderDto>
            {
                Data = mapper.Map<IEnumerable<TestOrderDto>>(dOrders.Data),
                TotalCount = dOrders.TotalCount,
                PageNumber = dOrders.PageNumber,
                PageSize = dOrders.PageSize
            };
        }

        public async Task<PaginationResult<TestOrderDto>> GetPatientOrdersAsync( string userId, PaginationParams? paginationParams)
        {
            var user = await userManager.Users.Include(U => U.PatientProfile).FirstOrDefaultAsync(U=> U.Id == userId);
            if (user?.PatientProfile == null || user?.PatientProfile?.Id == null)
                throw new KeyNotFoundException("Patient not found");


            var pOrders = await orderRepo.GetAllAsync(
                O => O.PatientId == user.PatientProfile.Id,
                paginationParams,
                q => q.Include(O => O.Doctor)
                       .Include(O => O.Patient)
                       .Include(O => O.Appointment),
                orderBy: A => A.OrderByDescending(a => a.Id)
                );
            return new PaginationResult<TestOrderDto>
            {
                Data = mapper.Map<IEnumerable<TestOrderDto>>(pOrders.Data),
                TotalCount = pOrders.TotalCount,
                PageNumber = pOrders.PageNumber,
                PageSize = pOrders.PageSize
            }; ;
        }
        public async Task<TestOrderDto> GetOrderByIdAsync(int OrderId, string userId, bool isPatient)
        {
            var Order = await orderRepo.GetByIdAsync(
                O => O.Id == OrderId,
                q => q.Include(O => O.Doctor)
                       .Include(O => O.Patient)
                       .Include(O => O.Appointment)
                );
            if (Order == null) throw new KeyNotFoundException("Order Not Found");
            if (isPatient && Order.Patient?.UserId != userId)
                throw new UnauthorizedAccessException("Access Denied");

            return mapper.Map<TestOrderDto>(Order);
        }



        public async Task<TestResultDto> GetTestResultByOrderIdAsync(int testOrderId, string userId, bool isPatient)
        {

            var result = await  resultRepo.GetByIdAsync(
                R => R.TestOrderId == testOrderId,
                q => q.Include(R => R.TestOrder)
                );
            if (result == null) throw new KeyNotFoundException("Result Not Found");
            if(isPatient)
            {
                var user = await userManager.Users.Include(U => U.PatientProfile).FirstOrDefaultAsync(U => U.Id == userId);
                if (user == null)
                    throw new KeyNotFoundException("User not found");

                var patientId = user.PatientProfile?.Id;
                if (patientId == null)
                    throw new InvalidOperationException("Patient profile not found");

                if (result.TestOrder == null)
                    throw new InvalidOperationException("Test order not loaded");

                if (result.TestOrder.PatientId != patientId)
                    throw new UnauthorizedAccessException("Access Denied");
            }
            return mapper.Map<TestResultDto>(result);
        }
        public async Task<TestResultDto> GetTestResultByIdAsync(int testResultId, string userId, bool isPatient)
        {
            var result = await resultRepo.GetByIdAsync(
                R => R.Id == testResultId,
                q => q.Include(R => R.TestOrder).ThenInclude(O => O.Patient)
                );
            if (result == null) throw new KeyNotFoundException("Result Not Found");
            if (isPatient && result.TestOrder?.Patient?.UserId != userId)
                throw new UnauthorizedAccessException("Access Denied");
            return mapper.Map<TestResultDto>(result);
        }

        public async Task<TestOrderResponseDto> PlaceNewOrderAsync(TestOrderRequestDto testOrderRequestDto)
        {
            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                var test = await catalogRepo.GetByIdAsync(T => T.Id == testOrderRequestDto.TestCatalogId);
                if (test == null)
                {
                    throw new KeyNotFoundException("Test Not Found");
                }
                var appointment = await appRepo.GetByIdAsync(
                    A => A.Id == testOrderRequestDto.AppointmentId,
                    q => q.Include(A => A.Patient).Include(A => A.Doctor)
                    );
                if (appointment == null)
                {
                    throw new KeyNotFoundException("Appointment Not Found");
                }
                var order = mapper.Map<TestOrder>(testOrderRequestDto);
                order.DoctorId = appointment.DoctorId;
                order.PatientId = appointment.PatientId;
                order.OrderedOn = DateTime.UtcNow;
                order.Status = TestOrderStatus.PendingPayment;
                await orderRepo.AddAsync(order);
                await orderRepo.SaveAsync();
                var testOrder = mapper.Map<TestOrderDto>(order);

                var invoiceDto = await invoiceService.AddLabTestToInvoiceAsync(order.AppointmentId, test.Id, order.Id);
                await transaction.CommitAsync();
                var patientUser = await userManager.Users.Include(U => U.PatientProfile)
                    .FirstOrDefaultAsync(U => U.PatientProfile.Id == appointment.PatientId);
                if (patientUser != null)
                {
                    await notificationService.SendNotificationAsync(
                    userId: patientUser.Id,
                    title: "طلب فحص جديد",
                    message: $"تم طلب فحص {test.Name} وتمت إضافته للفاتورة",
                    type: "LabTestOrder",
                    relatedId: order.Id,
                    relatedType: "TestOrder"
                    );
                }
                return new TestOrderResponseDto
                {
                    TestOrder = testOrder,
                    Invoice = invoiceDto
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<TestResult> UploadTestResultAsync(string userId,TestResultUploadDto testResultDto)
        {
            var order = await orderRepo.GetByIdAsync(O => O.Id == testResultDto.TestOrderId
            , q => q.Include(O => O.Patient).Include(O => O.Doctor)
            );
            if (order == null) throw new KeyNotFoundException("Order Not Found");
            if(order.Status != TestOrderStatus.ReadyForProcessing) throw new InvalidOperationException("can't upload result for this order");
            var exists = await resultRepo.GetByIdAsync(r => r.TestOrderId == testResultDto.TestOrderId);
            if (exists != null)
                throw new InvalidOperationException("Result already uploaded for this order");
            var testResult = new TestResult()
            {
                TestOrderId = testResultDto.TestOrderId,
                ResultType = testResultDto.ResultType,
                UploadedAt = DateTime.UtcNow,
                UploadedById = userId
            };
            switch (testResultDto.ResultType)
            {
                case TestResultType.Numeric:
                    if (testResultDto.NumericValue == null || String.IsNullOrWhiteSpace(testResultDto.Unit))
                    {
                        throw new ArgumentException("Numeric value and unit are required");
                    }
                    testResult.NumericValue = testResultDto.NumericValue; 
                    testResult.Unit = testResultDto.Unit;
                    break;
                case TestResultType.Text:
                    if (String.IsNullOrWhiteSpace(testResultDto.TextValue)) 
                    {
                        throw new ArgumentException("Text value required");

                    }
                    testResult.TextValue = testResultDto.TextValue;
                    break;
                case TestResultType.Image:
                case TestResultType.File:
                    if(testResultDto.File == null || testResultDto.File.Length == 0)
                    {
                        throw new ArgumentException("File is required for this result type");

                    }
                    var FileUrl = await storageService.SaveAsync(testResultDto.File);
                    testResult.FileUrl = FileUrl;
                    break;
            }
            await resultRepo.AddAsync(testResult);
            await resultRepo.SaveAsync();
            order.Status = TestOrderStatus.Completed;
            var patientUser = await userManager.Users.Include(U => U.PatientProfile)
                .FirstOrDefaultAsync(U => U.PatientProfile.Id == order.PatientId);
            if (patientUser != null)
            {
                await orderRepo.SaveAsync();
                await notificationService.SendNotificationAsync(
                    userId: patientUser.Id,
                    title: "نتيجة الفحص جاهزة",
                    message: $"تم رفع نتيجة الفحص الخاص بك بتاريخ {order.OrderedOn:yyyy-MM-dd HH:mm}، يمكنك الاطلاع عليها الآن.",
                    type: "TestResult",
                    relatedId: testResult.Id,
                    relatedType: "TestResult"
                );
            }
            var doctorUser = await userManager.Users.Include(U => U.DoctorProfile)
                .FirstOrDefaultAsync(U => U.DoctorProfile.Id == order.DoctorId);
            if (doctorUser != null)
            {
                await orderRepo.SaveAsync();
                await notificationService.SendNotificationAsync(
                    userId: doctorUser.Id,
                    title: "نتيجة الفحص جاهزة",
                    message: $"تم رفع نتيجة الفحص الذي طلبته بتاريخ {order.OrderedOn:yyyy-MM-dd HH:mm}، يمكنك الاطلاع عليها الآن.",
                    type: "TestResult",
                    relatedId: testResult.Id,
                    relatedType: "TestResult"
                );
            }
            return testResult;
        }

        public async Task<PaginationResult<TestOrderDto>> GetAllOrdersAsync(bool isManager ,PaginationParams? paginationParams)
        {
            var orders = await orderRepo.GetAllAsync(
                o => o.Status == TestOrderStatus.ReadyForProcessing,
                paginationParams,
                orderBy: A => A.OrderByDescending(a => a.Id)
                );
            if (isManager)
            {
                orders = await orderRepo.GetAllAsync(
                paginationParams: paginationParams,
                orderBy: A => A.OrderByDescending(a => a.Id)
                );
            }
            return new PaginationResult<TestOrderDto>
            {
                Data = mapper.Map<IEnumerable<TestOrderDto>>(orders.Data),
                TotalCount = orders.TotalCount,
                PageNumber = orders.PageNumber,
                PageSize = orders.PageSize
            };
        }

        public async Task<PaginationResult<TestOrderDto>> GetAppointmentOrdersAsync(int id, string userId, bool isPatient, PaginationParams? paginationParams)
        {
            var app = await appRepo.GetByIdAsync(A => A.Id == id, q => q.Include(A => A.Patient));
            if (app == null) throw new KeyNotFoundException("Appointment Not Found");
            if (isPatient && app.Patient?.UserId != userId)
                throw new UnauthorizedAccessException("Access Denied");
             var orders = await orderRepo.GetAllAsync(
                O => O.AppointmentId == id,
                paginationParams,
                q => q.Include(O => O.Doctor)
                       .Include(O => O.Patient)
                       .Include(O => O.Appointment)
                       , orderBy: A => A.OrderByDescending(a => a.Id)
                );
            return new PaginationResult<TestOrderDto>
            {
                Data = mapper.Map<IEnumerable<TestOrderDto>>(orders.Data),
                TotalCount = orders.TotalCount,
                PageNumber = orders.PageNumber,
                PageSize = orders.PageSize
            };
        }
    }
}

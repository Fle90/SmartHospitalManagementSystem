using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Core.Models.Enums;
using SmartHospitalSystem.Infrastructure.ApplicationDbContext;

namespace SmartHospitalSystem.Services.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ILogger<AppointmentService> logger;
        private readonly IConfiguration config;
        private readonly IEmailSender emailSender;
        private readonly IRepository<BankCard> bankCardRepo;
        private readonly IRepository<Payment> paymentRepo;
        private readonly IRepository<Patient> patientRepo;
        private readonly IRepository<Invoice> invoiceRepo;
        private readonly IRepository<Doctor> doctorRepo;
        private readonly IRepository<DoctorSchedule> doctorSchRepo;
        private readonly Microsoft.AspNetCore.Identity.UserManager<ApplicationUser> userManager;
        private readonly IRepository<Appointment> appointmentRepository;
        private readonly HospitalDbContext context;
        private readonly IMapper mapper;
        private readonly INotificationService notificationService;

        public AppointmentService(INotificationService notificationService, IRepository<Patient> patientRepo, ILogger<AppointmentService> logger,IConfiguration config, IEmailSender emailSender, IRepository<BankCard> bankCardRepo, IRepository<Payment> paymentRepo, IRepository<Invoice> invoiceRepo, IRepository<Doctor> doctorRepo,IRepository<DoctorSchedule> doctorSchRepo,UserManager<ApplicationUser> userManager,IRepository<Appointment> appointmentRepository,HospitalDbContext context,IMapper mapper)
        {
            this.logger = logger;
            this.config = config;
            this.emailSender = emailSender;
            this.bankCardRepo = bankCardRepo;
            this.paymentRepo = paymentRepo;
            this.invoiceRepo = invoiceRepo;
            this.doctorRepo = doctorRepo;
            this.doctorSchRepo = doctorSchRepo;
            this.userManager = userManager;
            this.appointmentRepository = appointmentRepository;
            this.context = context;
            this.mapper = mapper;
            this.patientRepo = patientRepo;
            this.notificationService = notificationService;
        }

        public async Task CancelAppointmentAsync(int appointmentId, string userId)
        {
            var appointmentTask = await appointmentRepository.GetByIdAsync(
                A=>A.Id == appointmentId,
                q => q.Include(A => A.Patient).ThenInclude(P => P.User)
                );
            if (appointmentTask == null) throw new KeyNotFoundException("Appointment Not Found");

            var user = await context.Users
                .Include(u => u.PatientProfile).Include(u => u.DoctorProfile)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user?.PatientProfile == null && user?.DoctorProfile == null)
                throw new UnauthorizedAccessException("User profile not found.");

            bool isDoctorCancelling = false;

            if (user.DoctorProfile != null && appointmentTask.DoctorId == user.DoctorProfile.Id)
            {
                isDoctorCancelling = true;
            }
            else if (user.PatientProfile != null && appointmentTask.PatientId == user.PatientProfile.Id)
            {
                
            }
            else
            {
                throw new UnauthorizedAccessException("You are not allowed to cancel this appointment.");
            }

            if (appointmentTask.Status != AppoinmentStatus.Scheduled)
                throw new InvalidOperationException("Only scheduled appointments can be canceled.");
            using var trans = context.Database.BeginTransaction();
            try
            {
                var invoice = await invoiceRepo.GetByIdAsync(
                        i => i.AppointmentId == appointmentId);
                if(invoice != null && invoice.InvoiceStatus == InvoiceStatus.Paid)
                {
                    var allPayments = await paymentRepo.GetAllAsync(
                            p => p.InvoiceId == invoice.Id && p.PaymentStatus == PaymentStatus.Success,
                            includeFunc: q => q.OrderByDescending(p => p.PaymentDate)
                        );
                    var originalPayment = allPayments.Data.FirstOrDefault();
                    if (originalPayment != null && originalPayment.PaidAmount > 0)
                    {
                        
                        var hospitalCard = await bankCardRepo.GetByIdAsync(hc => hc.HolderName == "HOSPITAL_MAIN_ACCOUNT");
                        if (hospitalCard == null) throw new InvalidOperationException("Hospital account not configured");

                        if (hospitalCard.Balance < originalPayment.PaidAmount)
                            throw new InvalidOperationException("Hospital insufficient funds for refund.");

                      
                        hospitalCard.Balance -= originalPayment.PaidAmount;

                        
                        BankCard customerCard = null;
                        if (originalPayment.BankCardId.HasValue)
                        {
                            customerCard = await bankCardRepo.GetByIdAsync(c => c.Id == originalPayment.BankCardId.Value);
                            if (customerCard != null)
                            {
                                customerCard.Balance += originalPayment.PaidAmount;
                            }
                        }
                        await bankCardRepo.SaveAsync(); 

                        
                        var refundPayment = new Payment
                        {
                            InvoiceId = invoice.Id,
                            
                            PaidAmount = -originalPayment.PaidAmount,

                            RemainingAmount = invoice.TotalAmount, 
                            PaymentMethod = originalPayment.PaymentMethod,
                            PaymentStatus = PaymentStatus.Success, 
                            TransactionNumber = "REF-" + Guid.NewGuid().ToString().Substring(0, 8), 
                            PaymentDate = DateTime.UtcNow,
                            BankCardId = customerCard?.Id,
                            Notes = $"Refund for Cancelled Appointment #{appointmentId}"
                        };

                        await paymentRepo.AddAsync(refundPayment);
                        await paymentRepo.SaveAsync();

                        
                    }
                }

               
                appointmentTask.Status = AppoinmentStatus.Cancelled;
                await appointmentRepository.UpdateAsync(appointmentTask);
                await appointmentRepository.SaveAsync();

                
                await trans.CommitAsync();

                if (isDoctorCancelling)
                {
                    var patientEmail = appointmentTask.Patient?.User?.Email;

                    
                    var patientName = $"{appointmentTask?.Patient?.FirstName} {appointmentTask?.Patient?.LastName}";
                    var doctorName = $"{user?.DoctorProfile?.FirstName} {user?.DoctorProfile?.LastName}";

                    if (!string.IsNullOrEmpty(patientEmail))
                    {
                        string subject = $"Important: Appointment Cancellation & Refund - Dr. {doctorName}";

                        
                        string body = $@"
                            <html>
                            <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                                <p>Dear <strong>{patientName}</strong>,</p>
                
                                <p>We regret to inform you that your upcoming appointment with <strong>Dr. {doctorName}</strong> has been cancelled due to unforeseen personal circumstances affecting the doctor.</p>
                
                                <p><strong>Refund Notice:</strong> We have successfully processed a full refund for this appointment. The funds have been returned to your original payment method and should reflect in your account shortly.</p>
                
                                <p>We sincerely apologize for any inconvenience this may cause. Your health is our priority, and we invite you to visit our website to reschedule with Dr. {doctorName} or book with another available specialist.</p>
                
                                <p style='margin-top: 20px;'>
                                    <a href='{config["FrontendUrl"]}' style='background-color: #007bff; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px;'>Book New Appointment</a>
                                </p>

                                <p style='margin-top: 30px; font-size: 0.9em; color: #777;'>
                                    Best Regards,<br>
                                    Smart Hospital Administration
                                </p>
                            </body>
                            </html>";

                        try
                        {
                            
                            await emailSender.SendEmailAsync(patientEmail,subject,body);
                        }
                        catch (Exception ex)
                        {
                            logger.LogError("Failed to send cancellation email", ex);
                        }
                    }
                }
            }
            catch
            {
                await trans.RollbackAsync();
                throw;
            }
        }

        public async Task<AppointmentDto> BookAppointmentAsync(int doctorId, DateTime? preferredDateTime, string userId)
        {
            var user = await userManager.Users
                .Include(u => u.PatientProfile)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new KeyNotFoundException("Patient not found");

            if (user.PatientProfile == null)
                throw new InvalidOperationException("Patient profile not found");

            DateTime appointmentTime = preferredDateTime.HasValue
                ? await BookSpecificTimeAsync(doctorId, preferredDateTime.Value)
                : await GetFirstAvailableSlotAsync(doctorId);

            var appointment = new Appointment
            {
                DoctorId = doctorId,
                PatientId = user.PatientProfile.Id,
                AppointmentDateTime = appointmentTime,
                Status = AppoinmentStatus.Pending
            };

            await appointmentRepository.AddAsync(appointment);
            await appointmentRepository.SaveAsync();

            var doctorUser = await userManager.Users
                .Include(u => u.DoctorProfile)
                .FirstOrDefaultAsync(u => u.DoctorProfile.Id == doctorId);
            if (doctorUser != null)
            {
                await notificationService.SendNotificationAsync(
                userId: doctorUser.Id,
                title: "موعد جديد",
                message: $"تم حجز موعد جديد يوم {appointmentTime:yyyy-MM-dd HH:mm}",
                type: "Appointment",
                relatedId: appointment.Id,
                relatedType: "Appointment"
                );
            }

            

            var fullAppointment = await appointmentRepository.GetByIdAsync(
                a => a.Id == appointment.Id,
                q => q
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                        .ThenInclude(d => d.Specialization));

            return mapper.Map<AppointmentDto>(fullAppointment);
        }


        public async Task<int> GetAppointmentCountAsync()
        {
            return await appointmentRepository.CountAsync() ;
        }

        public async Task<PaginationResult<AppointmentDto>> GetAllAppointmentsAsync(PaginationParams? paginationParams)
        {

            var appointments = await appointmentRepository.GetAllAsync(
                includeFunc: A => A.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d=> d.Specialization)
                ,paginationParams: paginationParams,
                orderBy: A => A.OrderByDescending(a => a.Id)
                );
            var pagedAppointments = new PaginationResult<AppointmentDto>()
            {
                PageSize = appointments.PageSize,
                PageNumber = appointments.PageNumber,
                TotalCount = appointments.TotalCount,
                Data = mapper.Map<IEnumerable<AppointmentDto>>(appointments.Data)
            };

            return pagedAppointments;
        }

        public async Task<PaginationResult<AppointmentDto>> GetAllDoctorAppointmentsAsync(string userId, PaginationParams? paginationParams)
        {
            var user = await context.Users.Include(u => u.DoctorProfile).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                throw new KeyNotFoundException("Doctor Not Found.");
            }
            if (user?.DoctorProfile == null)
            {
                throw new KeyNotFoundException("Doctor Not Found.");
            }
            var appointments = await appointmentRepository.GetAllAsync(
                A => A.DoctorId == user.DoctorProfile.Id && A.Status == AppoinmentStatus.Scheduled,
               includeFunc: A => A.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Specialization),
               paginationParams: paginationParams,
               orderBy: A => A.OrderByDescending(a => a.Id)
                );
            var pagedAppointments = new PaginationResult<AppointmentDto>()
            {
                PageSize = appointments.PageSize,
                PageNumber = appointments.PageNumber,
                TotalCount = appointments.TotalCount,
                Data = mapper.Map<IEnumerable<AppointmentDto>>(appointments.Data)
            };
            return pagedAppointments;
        }

        public async Task<PaginationResult<AppointmentDto>> GetAllPatientAppointmentsAsync(string userId, PaginationParams? paginationParams)
        {
            var user = await context.Users.Include(u => u.PatientProfile).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                throw new KeyNotFoundException(" patient not found.");
            }
            if (user?.PatientProfile == null)
            {
                throw new KeyNotFoundException(" patient not found.");
            }
            var appointments = await appointmentRepository.GetAllAsync(
                A => A.Patient.Id == user.PatientProfile.Id && (A.Status == AppoinmentStatus.Scheduled || A.Status == AppoinmentStatus.Pending),
                paginationParams,
                A => A.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Specialization),
                orderBy: A => A.OrderByDescending(a => a.Id)
                );
            var pagedAppointments = new PaginationResult<AppointmentDto>()
            {
                PageSize = appointments.PageSize,
                PageNumber = appointments.PageNumber,
                TotalCount = appointments.TotalCount,
                Data = mapper.Map<IEnumerable<AppointmentDto>>(appointments.Data)
            };
            return pagedAppointments;
        }

        public async Task CompleteAppointmentAsync(int appointmentId,string userId, AppointmentNoteDto appointmentNoteDto)
        {
            var appointmentTask = await appointmentRepository.GetByIdAsync(
                A => A.Id == appointmentId
                );
            if (appointmentTask == null)
                throw new KeyNotFoundException("Appointment Not Found");

            var user = await context.Users
                .Include(u => u.DoctorProfile)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user?.DoctorProfile == null)
                throw new UnauthorizedAccessException("User is not a doctor.");

            if (appointmentTask.DoctorId != user.DoctorProfile.Id)
                throw new UnauthorizedAccessException("You are not allowed to complete this appointment.");

            if (appointmentTask.Status != AppoinmentStatus.Scheduled)
                throw new InvalidOperationException("Only scheduled appointments can be completed.");


            appointmentTask.Status = AppoinmentStatus.Completed;
            appointmentTask.Notes = appointmentNoteDto?.Notes;
            await appointmentRepository.UpdateAsync(appointmentTask);
            await appointmentRepository.SaveAsync();
        }

        public  async Task<PaginationResult<AppointmentDto>> GetAllCompletedAppointmentsAsync(PaginationParams? paginationParams)
        {
            var CompletedAppointments = await appointmentRepository.GetAllAsync(
                A => A.Status == AppoinmentStatus.Completed,
                paginationParams,
                A => A.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Specialization),
                orderBy: A => A.OrderByDescending(a => a.Id)
                );

            var pagedAppointments = new PaginationResult<AppointmentDto>()
            {
                PageSize = CompletedAppointments.PageSize,
                PageNumber = CompletedAppointments.PageNumber,
                TotalCount = CompletedAppointments.TotalCount,
                Data = mapper.Map<IEnumerable<AppointmentDto>>(CompletedAppointments.Data)
            };
            return pagedAppointments;
        }

        public async Task<PaginationResult<AppointmentDto>> GetAllCanceledAppointmentsAsync(PaginationParams? paginationParams)
        {
            var CanceldAppointments = await appointmentRepository.GetAllAsync(
                    A => A.Status == AppoinmentStatus.Cancelled,
                    paginationParams,
                    A => A.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Specialization),
                    orderBy: A => A.OrderByDescending(a => a.Id)
                    );
            var pagedAppointments = new PaginationResult<AppointmentDto>()
            {
                PageSize = CanceldAppointments.PageSize,
                PageNumber = CanceldAppointments.PageNumber,
                TotalCount = CanceldAppointments.TotalCount,
                Data = mapper.Map<IEnumerable<AppointmentDto>>(CanceldAppointments.Data)
            };
            return pagedAppointments;
        }

        public async Task<PaginationResult<AppointmentDto>> GetAllCompletedPatientAppointmentsAsync(string userId, PaginationParams? paginationParams)
        {
            var user = await context.Users.Include(u => u.PatientProfile).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                throw new KeyNotFoundException(" patient not found.");
            }
            if (user?.PatientProfile == null)
            {
                throw new KeyNotFoundException(" patient not found.");
            }
            var completedAppointments = await appointmentRepository.GetAllAsync(
                A => A.PatientId == user.PatientProfile.Id && A.Status == AppoinmentStatus.Completed,
                    paginationParams,
                A => A.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Specialization),
                orderBy: A => A.OrderByDescending(a => a.Id)
                );
            var pagedAppointments = new PaginationResult<AppointmentDto>()
            {
                PageSize = completedAppointments.PageSize,
                PageNumber = completedAppointments.PageNumber,
                TotalCount = completedAppointments.TotalCount,
                Data = mapper.Map<IEnumerable<AppointmentDto>>(completedAppointments.Data)
            };
            return pagedAppointments;
        }

        public async Task<PaginationResult<AppointmentDto>> GetAllCanceledPatientAppointmentsAsync( string userId, PaginationParams? paginationParams)
        {

            var user = await context.Users.Include(u => u.PatientProfile).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                throw new KeyNotFoundException(" patient not found.");
            }
            if (user?.PatientProfile == null)
            {
                throw new KeyNotFoundException(" patient not found.");
            }
            var CanceledAppointments = await appointmentRepository.GetAllAsync(
                A => A.PatientId == user.PatientProfile.Id && A.Status == AppoinmentStatus.Cancelled,
                paginationParams,
                A => A.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Specialization),
                orderBy: A => A.OrderByDescending(a => a.Id)
                );
            var pagedAppointments = new PaginationResult<AppointmentDto>()
            {
                PageSize = CanceledAppointments.PageSize,
                PageNumber = CanceledAppointments.PageNumber,
                TotalCount = CanceledAppointments.TotalCount,
                Data = mapper.Map<IEnumerable<AppointmentDto>>(CanceledAppointments.Data)
            };
            return pagedAppointments;
        }

        private static DateTime NormalizeToSlot(DateTime dt)
        {
            // مثال: يثبت الوقت على أقرب slot نصف ساعة
            var minute = dt.Minute < 30 ? 0 : 30;
            return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, minute, 0, DateTimeKind.Unspecified);
        }
        private TimeZoneInfo GetSudanTimeZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Africa/Khartoum");
            }
            catch
            {
                return TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
            }
        }
        private async Task<DateTime> BookSpecificTimeAsync(int doctorId, DateTime requestedTime)
        {
            var doctor = await doctorRepo.GetByIdAsync(d => d.Id == doctorId);
            if (doctor == null)
                throw new KeyNotFoundException("Doctor not found");

            var slotTime = NormalizeToSlot(requestedTime);
            var sudanTimeZone = GetSudanTimeZone();
            var nowSudan = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, sudanTimeZone);

            if (slotTime <= nowSudan)
                throw new InvalidOperationException("Cannot book an appointment in the past.");
            // لو داير تمنع أي وقت غير مضبوظ على 00 أو 30
            if (requestedTime.Minute != 0 && requestedTime.Minute != 30)
                throw new InvalidOperationException("Please choose a 30-minute appointment slot.");

            var day = slotTime.DayOfWeek;
            var time = slotTime.TimeOfDay;

            var schedule = await doctorSchRepo.GetByIdAsync(s =>
                s.DoctorId == doctorId &&
                s.DayOfWeek == day &&
                time >= s.StartTime &&
                time.Add(TimeSpan.FromMinutes(30)) <= s.EndTime);

            if (schedule == null)
                throw new InvalidOperationException("Doctor not available at this time");

            var exists = await appointmentRepository.GetByIdAsync(a =>
                a.DoctorId == doctorId &&
                a.AppointmentDateTime == slotTime &&
                (a.Status == AppoinmentStatus.Scheduled || a.Status == AppoinmentStatus.Pending));

            if (exists != null)
                throw new InvalidOperationException("This slot is already booked");

            return slotTime;
        }
        private static DateTime RoundUpToNext30Minutes(DateTime dt)
        {
            int minutesToAdd = 30 - (dt.Minute % 30);
            if (minutesToAdd == 30 && dt.Second == 0 && dt.Millisecond == 0)
                return dt;

            return new DateTime(
                dt.Year, dt.Month, dt.Day,
                dt.Hour, dt.Minute, 0, dt.Kind
            ).AddMinutes(minutesToAdd);
        }

        private async Task<DateTime> GetFirstAvailableSlotAsync(int doctorId)
        {
            var doctor = await doctorRepo.GetByIdAsync(
                d => d.Id == doctorId,
                q => q.Include(d => d.Schedules));

            if (doctor == null)
                throw new KeyNotFoundException("Doctor not found");
            var sudanTimeZone = GetSudanTimeZone();
            var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, sudanTimeZone);
            var startDate = now.Date;
            var endDate = startDate.AddDays(14);

            var bookedAppointments = await appointmentRepository.GetAllAsync(a =>
                a.DoctorId == doctorId &&
                a.AppointmentDateTime >= startDate &&
                a.AppointmentDateTime <= endDate &&
                (a.Status == AppoinmentStatus.Scheduled || a.Status == AppoinmentStatus.Pending));

            var bookedSlots = bookedAppointments.Data
                .Select(a => a.AppointmentDateTime)
                .ToHashSet();

            for (int i = 0; i < 14; i++)
            {
                var date = startDate.AddDays(i);
                var schedule = doctor.Schedules.FirstOrDefault(s => s.DayOfWeek == date.DayOfWeek);

                if (schedule == null)
                    continue;

                var dayScheduleStart = date.Add(schedule.StartTime);
                var dayScheduleEnd = date.Add(schedule.EndTime);

                var slot = dayScheduleStart;

                if (date == now.Date)
                {
                    var nextValidTime = RoundUpToNext30Minutes(now);
                    if (nextValidTime > slot)
                        slot = nextValidTime;

                    if (slot < dayScheduleStart)
                        slot = dayScheduleStart;
                }

                while (slot.AddMinutes(30) <= dayScheduleEnd)
                {
                    if (slot >= now && !bookedSlots.Contains(slot))
                        return slot;

                    slot = slot.AddMinutes(30);
                }
            }

            throw new InvalidOperationException("No available appointments");
        }
        public async Task CancelExpiredAppointmentsAsync()
        {
            var expirationTime = DateTime.UtcNow.AddMinutes(-15);

            var expiredAppointments = await appointmentRepository.GetAllAsync(
                a => a.Status == AppoinmentStatus.Pending && a.CreatedAt <= expirationTime,
               includeFunc: q => q.Include(a => a.Invoice)
            );

            foreach (var app in expiredAppointments.Data)
            {
                app.Status = AppoinmentStatus.Cancelled;

                if (app.Invoice != null)
                {
                    app.Invoice.InvoiceStatus = InvoiceStatus.Cancelled;
                }
            }

            await appointmentRepository.SaveAsync();
        }

        public async Task<MedicalRecordViewDto> GetPatientAppointmentsMedicalViewAsync(string userId, int patientId)
        {
            var user = await context.Users.Include(u => u.DoctorProfile).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user?.DoctorProfile == null)
            {
                throw new KeyNotFoundException(" Doctor not found.");
            }
            var patient = await patientRepo.GetByIdAsync(p => p.Id == patientId);
            if (patient == null)
            {
                throw new KeyNotFoundException("Patient not found.");
            }
            var appointments = await appointmentRepository.GetAllAsync( filter: A => A.PatientId == patient.Id && A.Status == AppoinmentStatus.Completed,
            includeFunc: A => A.Include(a => a.Patient)
            .Include(a => a.Prescription)
            .ThenInclude(p => p.PrescriptionItems)
            .ThenInclude(i => i.DrugCatalog)
            .Include(a => a.TestOrders)
            .ThenInclude(t => t.TestCatalog)
            .Include(a => a.TestOrders)
            .ThenInclude(t => t.TestResult)
            .Include(a => a.Doctor)
            .ThenInclude(d => d.Specialization)
            );

            var result = new MedicalRecordViewDto
            {
                PatientId = patient.Id,
                PatientName = $"{patient.FirstName} {patient.LastName}"
            };

            result.Appointments = appointments.Data.Select(a => new AppointmentMedicalViewDto
            {
                AppointmentId = a.Id,
                AppointmentDateTime = a.AppointmentDateTime,
                Status = a.Status,
                DoctorName = $"{a.Doctor.FirstName} {a.Doctor.LastName}",
                Notes = a.Notes,
                DoctorSpecialization = a.Doctor.Specialization?.Name ?? string.Empty,

                TestOrders = a.TestOrders.Select(t => new TestOrderMedicalViewDto
                {
                    TestOrderId = t.Id,
                    TestName = t.TestCatalog?.Name ?? string.Empty,
                    Status = t.Status,
                    OrderedOn = t.OrderedOn,
                    Result = t.TestResult == null ? null : new TestResultDto
                    {
                        Id = t.TestResult.Id,
                        ResultType = t.TestResult.ResultType,
                        NumericValue = t.TestResult.NumericValue,
                        Unit = t.TestResult.Unit,
                        FileUrl = t.TestResult.FileUrl,
                        TextValue = t.TestResult.TextValue,
                        UploadedAt = t.TestResult.UploadedAt
                    }
                }).ToList(),

                Prescriptions = a.Prescription == null
                        ? new List<PrescriptionMedicalViewDto>()
                        : new List<PrescriptionMedicalViewDto>
                        {
                    new PrescriptionMedicalViewDto
                    {
                        PrescriptionId = a.Prescription.Id,
                        DateIssued = a.Prescription.DateIssued,
                        Status = a.Prescription.Status,
                        Items = a.Prescription.PrescriptionItems.Select(i => new PrescriptionItemMedicalViewDto
                        {
                            Id = i.DrugCatalogId,
                            Quantity = i.Quantity,
                            TradeName = i.DrugCatalog.TradeName,
                            GenericName = i.DrugCatalog.GenericName,
                            Instructions = i.Instructions
                        }).ToList()
                    }
                        }
            }).ToList();

            return result;
        }
    }
}

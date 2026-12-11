using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Infrastructure.ApplicationDbContext;
using SmartHospitalSystem.Infrastructure.Repositories;
using SmartHospitalSystem.Services.Mapping;
using SmartHospitalSystem.Services.Services;
using System.ComponentModel;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;

namespace SmartHospital
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            }); 
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(xmlPath);
                }
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Hospital API", Version = "v1" });
            } );
            var frontendUrl = builder.Configuration["FrontendUrl"] ?? string.Empty;

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    
                    if (!string.IsNullOrWhiteSpace(frontendUrl))
                    {

                        var origins = frontendUrl.Split(',',
                           StringSplitOptions.RemoveEmptyEntries |
                           StringSplitOptions.TrimEntries);

                        policy.WithOrigins(origins)
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    }
                });
            });



            builder.Services.AddDbContext<HospitalDbContext>(op =>
            {
                op.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IEmailSender, EmailSender>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.AddScoped<IDoctorScheduleService, DoctorScheduleService>();
            builder.Services.AddScoped<IInvoiceService, InvoiceService>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<IPrescriptionService, PrescriptionService>();
            builder.Services.AddScoped<ITestCatalogeService, TestCatalogService>();
            builder.Services.AddScoped<ITestOrderService, TestOrderService>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();
            builder.Services.AddScoped<IBanksService, BanksService>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddHttpClient<IDoctorRecommendationService, DoctorRecommendationService>();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(op =>
            {
                op.Password.RequireDigit = true;
                op.Password.RequireLowercase = true;
                op.Password.RequireUppercase = true;
                op.Password.RequireNonAlphanumeric = false;
                op.Password.RequiredLength = 6;
                op.User.RequireUniqueEmail = true;
                op.Lockout.MaxFailedAccessAttempts = 5;
               
            }).AddEntityFrameworkStores<HospitalDbContext>().AddDefaultTokenProviders();
            builder.Services.AddAutoMapper(cfg => { } , typeof(DoctorProfile).Assembly);
            var jwtSettings = builder.Configuration.GetSection("JwtSettings");

            var keyValue = jwtSettings["Key"];

            if (string.IsNullOrWhiteSpace(keyValue))
            {
                throw new Exception("JWT Key is missing!");
            }
            builder.Services.AddAuthentication(op =>
            {
                op.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                op.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(op =>
            {
                op.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
                    ValidAudience = builder.Configuration["JwtSettings:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyValue))
                };
            });

            var app = builder.Build();

            var enableSwaggerInProd = builder.Configuration.GetValue<bool>("EnableSwaggerInProduction");
            if (app.Environment.IsDevelopment() || enableSwaggerInProd)
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hospital API v1");
                });
            }


            app.UseMiddleware<ExceptionMiddleware>();


            app.UseStaticFiles();

            app.UseHttpsRedirection();

            app.UseRouting();


            app.UseCors("AllowFrontend");


            app.UseAuthentication();

            app.UseAuthorization();
            

            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    await DbInitializer.SeedRolesAndAdminAsync(services);
                    await DbInitializer.SeedStaffUsersAsync(services);
                    await DbInitializer.SeedInsuranceCompaniesAsync(services);
                    await DbInitializer.SeedInsurancePlansAsync(services);
                    await DbInitializer.SeedMassivePatientsAsync(services, 50);
                    await DbInitializer.SeedSpecializationsAsync(services);
                    await DbInitializer.SeedDoctorsAsync(services);
                    await DbInitializer.SeedBankProvidersAsync(services);
                    await DbInitializer.SeedBankCardsAsync(services);
                    await DbInitializer.SeedDrugCatalogAsync(services);
                    await DbInitializer.SeedTestCategoriesAsync(services);
                    await DbInitializer.SeedTestCatalogAsync(services);
                    await DbInitializer.SeedAppointmentsWithFullDataAsync(services);
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred while seeding the database");
                }
            }
           
            app.Run();
        }
    }
}

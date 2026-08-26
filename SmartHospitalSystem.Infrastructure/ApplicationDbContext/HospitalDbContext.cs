using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace SmartHospitalSystem.Infrastructure.ApplicationDbContext
{

    public class HospitalDbContext : IdentityDbContext<ApplicationUser,IdentityRole,string>
    {
        
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<DrugCatalog> DrugCatalogs { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Payment> Payments { get; set; }       
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<PrescriptionItem> PrescriptionItems { get; set; }
        public DbSet<Specialization> Specializations { get; set; }
        public DbSet<TestCatalog> TestCatalogs { get; set; }
        public DbSet<TestCategory> TestCategories { get; set; }
        public DbSet<TestOrder> TestOrders { get; set; }
        public DbSet<TestResult> TestResults { get; set; }
        public DbSet<InsuranceCompany> InsuranceCompanies { get; set; }
        public DbSet<InsurancePlan> InsurancePlans { get; set; }
        public DbSet<PatientInsurance> PatientInsurances { get; set; }
        public DbSet<BankCard> BankCards { get; set; }
        public DbSet<BankProvider> BankProviders { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        public HospitalDbContext(DbContextOptions<HospitalDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(typeof(PatientConfiguration).Assembly);
            base.OnModelCreating(builder);
            builder.Entity<Patient>()
                .HasQueryFilter(p => !p.IsDeleted);
        }
      
    }
}

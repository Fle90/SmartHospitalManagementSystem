using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHospitalSystem.Core.Models;


namespace SmartHospitalSystem.Infrastructure.Configurations
{
    public class PatientInsuranceConfiguration:IEntityTypeConfiguration<PatientInsurance>
    {
        public void Configure(EntityTypeBuilder<PatientInsurance> builder)
        {
            builder.HasOne(pi => pi.Patient)
                .WithOne(p => p.patientInsurance)
                .HasForeignKey<PatientInsurance>(pi => pi.PatientId);

            builder.HasOne(pi => pi.InsurancePlan)
                .WithMany()
                .HasForeignKey(pi => pi.InsurancePlanId);
        }
    }
}

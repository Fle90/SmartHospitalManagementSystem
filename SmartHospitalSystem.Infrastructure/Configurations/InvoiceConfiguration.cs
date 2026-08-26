using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHospitalSystem.Core.Models;


namespace SmartHospitalSystem.Infrastructure.Configurations
{
    public class InvoiceConfiguration:IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.Property(i => i.TotalAmount).HasColumnType("decimal(18,2)");
            builder.Property(i => i.AmountToPay).HasColumnType("decimal(18,2)");
            builder.Property(i => i.InsuranceCoveredAmount)
           .HasPrecision(18, 2);

            builder.HasOne(i => i.Patient)
                .WithMany()
                .HasForeignKey(i => i.PatientId);

            builder.HasIndex(i => i.AppointmentId)
                    .IsUnique(false);
        }
    }
}

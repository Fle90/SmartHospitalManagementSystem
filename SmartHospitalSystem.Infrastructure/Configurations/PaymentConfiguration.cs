using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHospitalSystem.Core.Models;

namespace SmartHospitalSystem.Infrastructure.Configurations
{
    public class PaymentConfiguration:IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.Property(p => p.PaidAmount).HasColumnType("decimal(18,2)");
            builder.Property(p => p.RemainingAmount).HasColumnType("decimal(18,2)");

            builder.HasOne(p => p.BankCard)
                .WithMany()
                .HasForeignKey(p => p.BankCardId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}

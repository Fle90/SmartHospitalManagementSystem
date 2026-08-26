

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHospitalSystem.Core.Models;

namespace SmartHospitalSystem.Infrastructure.Configurations
{
    public class InvoiceItemConfiguration:IEntityTypeConfiguration<InvoiceItem>
    {
        public void Configure(EntityTypeBuilder<InvoiceItem> builder)
        {
            builder.Property(i => i.UnitPrice)
                .HasPrecision(18, 2);

            builder.Property(i => i.Subtotal)
                .HasPrecision(18, 2);

            builder.Property(i => i.InsurancePercentage)
                .HasPrecision(5, 2); 

            builder.Property(i => i.InsuranceAmount)
                .HasPrecision(18, 2);

            builder.Property(i => i.PatientAmount)
                .HasPrecision(18, 2);
        }
    }
}

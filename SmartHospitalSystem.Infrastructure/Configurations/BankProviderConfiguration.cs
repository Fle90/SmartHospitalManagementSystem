using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHospitalSystem.Core.Models;


namespace SmartHospitalSystem.Infrastructure.Configurations
{
    public class BankProviderConfiguration:IEntityTypeConfiguration<BankProvider>
    {
        public void Configure(EntityTypeBuilder<BankProvider> builder)
        {
            builder.Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(100);
        }
    }
}

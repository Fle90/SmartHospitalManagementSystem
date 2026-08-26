using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHospitalSystem.Core.Models;


namespace SmartHospitalSystem.Infrastructure.Configurations
{
    public class TestResultConfiguration :IEntityTypeConfiguration<TestResult>
    {
        public void Configure(EntityTypeBuilder<TestResult> builder)
        {
            builder.Property(r => r.NumericValue)
            .HasPrecision(18, 4);
            builder.Property(r => r.FileUrl).HasMaxLength(500);
        }
    }
}

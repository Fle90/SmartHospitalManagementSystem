

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHospitalSystem.Core.Models;

namespace SmartHospitalSystem.Infrastructure.Configurations
{
    public class InsurancePlanConfiguration:IEntityTypeConfiguration<InsurancePlan>
    {
        public void Configure(EntityTypeBuilder<InsurancePlan> builder)
        {
            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.Property(p => p.CoverageRulesJson).HasColumnType("nvarchar(max)");

            builder.HasOne(p => p.InsuranceCompany)
                .WithMany(c => c.Plans)
                .HasForeignKey(p => p.InsuranceCompanyId);
        }
    }
}

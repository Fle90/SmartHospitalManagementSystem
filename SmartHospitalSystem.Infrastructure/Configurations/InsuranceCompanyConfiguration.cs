

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHospitalSystem.Core.Models;

namespace SmartHospitalSystem.Infrastructure.Configurations
{
    public class InsuranceCompanyConfiguration:IEntityTypeConfiguration<InsuranceCompany>
    {
        public void  Configure(EntityTypeBuilder<InsuranceCompany> builder)
        {
            builder.Property(i => i.Name).IsRequired().HasMaxLength(100);
        }
    }
}

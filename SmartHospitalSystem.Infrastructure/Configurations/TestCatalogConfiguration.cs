using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHospitalSystem.Core.Models;


namespace SmartHospitalSystem.Infrastructure.Configurations
{
    public class TestCatalogConfiguration:IEntityTypeConfiguration<TestCatalog>
    {
        public void Configure(EntityTypeBuilder<TestCatalog> builder)
        {
            builder.Property(t => t.Price).HasColumnType("decimal(18,2)");
        }
    }
}

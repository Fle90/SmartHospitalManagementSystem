using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHospitalSystem.Core.Models;


namespace SmartHospitalSystem.Infrastructure.Configurations
{
    public class DrugCatalogConfiguration : IEntityTypeConfiguration<DrugCatalog>
    {
        public void Configure(EntityTypeBuilder<DrugCatalog> builder)
        {
            builder.Property(d => d.TradeName).IsRequired().HasMaxLength(100);
            builder.Property(d => d.Price).HasColumnType("decimal(18,2)");
        }
    }
}

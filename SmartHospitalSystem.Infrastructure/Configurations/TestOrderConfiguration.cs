using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHospitalSystem.Core.Models;

public class TestOrderConfiguration : IEntityTypeConfiguration<TestOrder>
{
    public void Configure(EntityTypeBuilder<TestOrder> builder)
    {
        builder.HasOne(o => o.TestResult)
            .WithOne(r => r.TestOrder)
            .HasForeignKey<TestResult>(r => r.TestOrderId);
    }
}

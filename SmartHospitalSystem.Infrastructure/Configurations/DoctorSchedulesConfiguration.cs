using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace SmartHospitalSystem.Infrastructure.Configurations
{
    public class DoctorSchedulesConfiguration : IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
                    builder.HasOne(ds => ds.Doctor)
                        .WithMany(d => d.Schedules)
                        .HasForeignKey(ds => ds.DoctorId)
                        .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

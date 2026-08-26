using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Infrastructure.Configurations
{
    public  class BankCardConfiguration:IEntityTypeConfiguration<BankCard>
    {
        public void Configure(EntityTypeBuilder<BankCard> builder)
        {
            builder.Property(c => c.CardNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(c => c.HolderName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Balance)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(c => c.BankProvider)
                .WithMany(p => p.Cards)
                .HasForeignKey(c => c.BankProviderId);
        }
    }
}

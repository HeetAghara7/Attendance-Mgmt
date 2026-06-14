using System;
using AttendanceMgmt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AttendanceMgmt.Data.Configuration;

public class PublicHolidayConfiguration : IEntityTypeConfiguration<PublicHoliday>
{
    public void Configure(EntityTypeBuilder<PublicHoliday> builder)
    {
        builder.ToTable("PublicHolidays");

        builder.HasKey(ph => ph.Id);

        builder.Property(ph => ph.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(ph => ph.Date)
               .IsRequired();

        builder.HasOne(ph => ph.CreatedByUser)
                .WithMany(u => u.CreatedHolidays)
               .HasForeignKey(ph => ph.CreatedBy)
               .OnDelete(DeleteBehavior.Restrict);
    }

}

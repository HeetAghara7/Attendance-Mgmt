using System;
using AttendanceMgmt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AttendanceMgmt.Data.Configuration;

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Status)
               .IsRequired();

        builder.Property(a => a.AttendanceType);
               

        builder.Property(a => a.Date)
               .IsRequired();

        builder.Property(a => a.CreatedAt)
               .IsRequired();

        builder.HasOne(a => a.Employee)
                .WithMany(u => u.EmployeeAttendances)
               .HasForeignKey(a => a.EmployeeId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.ModifiedByUser)
               .WithMany(u => u.ModifiedAttendances)
               .HasForeignKey(a => a.ModifiedBy)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

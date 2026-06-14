using AttendanceMgmt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AttendanceMgmt.Data.Configuration;

public class AttendanceRegularizationConfiguration
                : IEntityTypeConfiguration<AttendanceRegularize>
{
    public void Configure(EntityTypeBuilder<AttendanceRegularize> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reason)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.ManagerRemark)
            .HasMaxLength(300);

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.RequestedStatus)
            .IsRequired();

        builder.Property(x => x.CurrentStatus)
            .IsRequired();

        builder.Property(x => x.RequestedAt)
            .IsRequired();

        builder.HasOne(x => x.Attendance)
            .WithMany(x => x.AttendanceRegularizes)
            .HasForeignKey(x => x.AttendanceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ar => ar.Employee)
            .WithMany(u => u.EmployeeAttendanceRegularizes)
            .HasForeignKey(ar => ar.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ar => ar.ActionByUser)
            .WithMany(u => u.ActionAttendanceRegularizes)
            .HasForeignKey(ar => ar.ActionBy)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.EmployeeId);

        builder.HasIndex(x => x.AttendanceId);

        builder.HasIndex(x => x.Status);

        builder.HasIndex(x => new
        {
            x.EmployeeId,
            x.Status
        });
    }
}

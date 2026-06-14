using AttendanceMgmt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AttendanceMgmt.Data.Configuration;

public class LeaveBalanceConfiguration : IEntityTypeConfiguration<LeaveBalance>
{
    public void Configure(EntityTypeBuilder<LeaveBalance> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TotalPaidLeave)
            .IsRequired();

        builder.Property(x => x.UsedPaidLeave)
            .IsRequired();

        builder.Property(x => x.UsedUnpaidLeave)
            .IsRequired();

        builder.Property(x => x.Year)
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithMany(x => x.LeaveBalances)
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Prevent duplicate month/year entry
        builder.HasIndex(x => new
        {
            x.EmployeeId,
            x.Year
        }).IsUnique();
    }

}

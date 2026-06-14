using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceMgmt.Data.Migrations
{
    /// <inheritdoc />
    public partial class CarryForwardLeave : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "allocated_paid_leave",
                table: "leave_balances",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "available_leave",
                table: "leave_balances",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "carry_forward_paid_leave",
                table: "leave_balances",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "allocated_paid_leave",
                table: "leave_balances");

            migrationBuilder.DropColumn(
                name: "available_leave",
                table: "leave_balances");

            migrationBuilder.DropColumn(
                name: "carry_forward_paid_leave",
                table: "leave_balances");
        }
    }
}

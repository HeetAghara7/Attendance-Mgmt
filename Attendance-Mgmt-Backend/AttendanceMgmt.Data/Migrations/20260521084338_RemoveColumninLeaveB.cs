using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceMgmt.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveColumninLeaveB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "available_leave",
                table: "leave_balances");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "available_leave",
                table: "leave_balances",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}

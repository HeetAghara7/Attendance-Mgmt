using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceMgmt.Data.Migrations
{
    /// <inheritdoc />
    public partial class Removemonthcolumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_leave_balances_employee_id_month_year",
                table: "leave_balances");

            migrationBuilder.DropColumn(
                name: "month",
                table: "leave_balances");

    
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_leave_balances_employee_id_year",
                table: "leave_balances");

            migrationBuilder.AddColumn<int>(
                name: "month",
                table: "leave_balances",
                type: "integer",
                nullable: false,
                defaultValue: 0);


        }
    }
}

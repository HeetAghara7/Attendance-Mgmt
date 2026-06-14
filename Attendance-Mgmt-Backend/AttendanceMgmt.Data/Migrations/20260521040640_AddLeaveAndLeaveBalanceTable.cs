using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AttendanceMgmt.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLeaveAndLeaveBalanceTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.CreateTable(
        name: "leaves",
        columns: table => new
        {
            id = table.Column<int>(nullable: false)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

            employee_id = table.Column<int>(nullable: false),

            start_date = table.Column<DateOnly>(nullable: false),
            end_date = table.Column<DateOnly>(nullable: false),

            reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),

            status = table.Column<string>(nullable: false),
            type = table.Column<string>(nullable: false),

            total_days = table.Column<int>(nullable: false),

            created_at = table.Column<DateTime>(nullable: false, defaultValueSql: "NOW()"),

            approved_by = table.Column<int>(nullable: true)
        },
        constraints: table =>
        {
            table.PrimaryKey("pk_leaves", x => x.id);

            table.ForeignKey(
                name: "fk_leaves_users_employee_id",
                column: x => x.employee_id,
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        });

    migrationBuilder.CreateTable(
        name: "leave_balances",
        columns: table => new
        {
            id = table.Column<int>(nullable: false)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

            employee_id = table.Column<int>(nullable: false),
            month = table.Column<int>(nullable: false),
            year = table.Column<int>(nullable: false),

            total_paid_leave = table.Column<int>(nullable: false),
            used_paid_leave = table.Column<int>(nullable: false),
            used_unpaid_leave = table.Column<int>(nullable: false)
        },
        constraints: table =>
        {
            table.PrimaryKey("pk_leave_balances", x => x.id);

            table.ForeignKey(
                name: "fk_leave_balances_users_employee_id",
                column: x => x.employee_id,
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        });

    migrationBuilder.CreateIndex(
        name: "ix_leaves_employee_id",
        table: "leaves",
        column: "employee_id");

    migrationBuilder.CreateIndex(
        name: "ix_leave_balances_employee_id_month_year",
        table: "leave_balances",
        columns: new[] { "employee_id", "month", "year" },
        unique: true);
}

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_leave_balances_users_employee_id",
                table: "leave_balances");

            migrationBuilder.DropForeignKey(
                name: "fk_leaves_users_employee_id",
                table: "leaves");

            migrationBuilder.DropPrimaryKey(
                name: "pk_leaves",
                table: "leaves");

            migrationBuilder.DropPrimaryKey(
                name: "pk_leave_balances",
                table: "leave_balances");

            migrationBuilder.RenameTable(
                name: "leaves",
                newName: "leave");

            migrationBuilder.RenameTable(
                name: "leave_balances",
                newName: "leave_balance");

            migrationBuilder.RenameIndex(
                name: "ix_leaves_employee_id",
                table: "leave",
                newName: "ix_leave_employee_id");

            migrationBuilder.RenameIndex(
                name: "ix_leave_balances_employee_id_month_year",
                table: "leave_balance",
                newName: "ix_leave_balance_employee_id_month_year");

            migrationBuilder.AddPrimaryKey(
                name: "pk_leave",
                table: "leave",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_leave_balance",
                table: "leave_balance",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_leave_users_employee_id",
                table: "leave",
                column: "employee_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_leave_balance_users_employee_id",
                table: "leave_balance",
                column: "employee_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

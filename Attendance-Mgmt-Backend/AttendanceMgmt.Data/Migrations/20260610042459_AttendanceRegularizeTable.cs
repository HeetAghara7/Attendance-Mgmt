using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AttendanceMgmt.Data.Migrations
{
    /// <inheritdoc />
    public partial class AttendanceRegularizeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "attendance_regularizes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    attendance_id = table.Column<int>(type: "integer", nullable: false),
                    employee_id = table.Column<int>(type: "integer", nullable: false),
                    requested_status = table.Column<int>(type: "integer", nullable: false),
                    requested_attendance_type = table.Column<int>(type: "integer", nullable: true),
                    current_status = table.Column<int>(type: "integer", nullable: false),
                    current_attendance_type = table.Column<int>(type: "integer", nullable: true),
                    reason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    manager_remark = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    action_by = table.Column<int>(type: "integer", nullable: true),
                    requested_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    action_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_attendance_regularizes", x => x.id);
                    table.ForeignKey(
                        name: "fk_attendance_regularizes_attendances_attendance_id",
                        column: x => x.attendance_id,
                        principalTable: "attendances",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_attendance_regularizes_users_action_by",
                        column: x => x.action_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_attendance_regularizes_users_employee_id",
                        column: x => x.employee_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_attendance_regularizes_action_by",
                table: "attendance_regularizes",
                column: "action_by");

            migrationBuilder.CreateIndex(
                name: "ix_attendance_regularizes_attendance_id",
                table: "attendance_regularizes",
                column: "attendance_id");

            migrationBuilder.CreateIndex(
                name: "ix_attendance_regularizes_employee_id",
                table: "attendance_regularizes",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_attendance_regularizes_employee_id_status",
                table: "attendance_regularizes",
                columns: new[] { "employee_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_attendance_regularizes_status",
                table: "attendance_regularizes",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "attendance_regularizes");
        }
    }
}

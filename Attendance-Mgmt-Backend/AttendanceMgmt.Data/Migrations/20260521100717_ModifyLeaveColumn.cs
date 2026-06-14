using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceMgmt.Data.Migrations
{
    /// <inheritdoc />
    public partial class ModifyLeaveColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "manager_comment",
                table: "leaves",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "modify_at",
                table: "leaves",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceMgmt.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLeaveTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
            name: "status",
            table: "leaves");

            migrationBuilder.DropColumn(
                name: "type",
                table: "leaves");

            migrationBuilder.AddColumn<int>(
                name: "status",
                table: "leaves",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "type",
                table: "leaves",
                nullable: false,
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

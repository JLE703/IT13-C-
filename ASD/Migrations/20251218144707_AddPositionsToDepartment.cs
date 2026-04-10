using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASD.Migrations
{
    /// <inheritdoc />
    public partial class AddPositionsToDepartment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Positions",
                table: "Departments",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Positions",
                table: "Departments");
        }
    }
}

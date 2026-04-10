using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASD.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleAttendanceData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "AttendanceRecords",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedDate",
                table: "AttendanceRecords",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "AttendanceRecords");

            migrationBuilder.DropColumn(
                name: "VerifiedDate",
                table: "AttendanceRecords");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASD.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleAttendanceData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AttendanceRecords",
                columns: new[] { "EmployeeId", "AttendanceDate", "TimeIn", "TimeOut", "Status", "IsLate", "LateMinutes", "CreatedDate", "IsVerified", "VerifiedDate" },
                values: new object[,]
                {
                    { "EMP001", System.DateTime.Today, "09:00:00 AM", "05:00:00 PM", "Present", false, 0, System.DateTime.Now, true, System.DateTime.Now },
                    { "EMP001", System.DateTime.Today.AddDays(-1), "09:15:00 AM", "05:00:00 PM", "Late", true, 15, System.DateTime.Now, true, System.DateTime.Now },
                    { "EMP001", System.DateTime.Today.AddDays(-2), "09:00:00 AM", null, "Present", false, 0, System.DateTime.Now, false, null },
                    { "EMP001", System.DateTime.Today.AddDays(-3), null, null, "Absent", false, 0, System.DateTime.Now, false, null },
                    { "EMP001", System.DateTime.Today.AddDays(-4), "09:30:00 AM", "05:15:00 PM", "Late", true, 30, System.DateTime.Now, true, System.DateTime.Now },
                    { "EMP001", System.DateTime.Today.AddDays(-5), "08:45:00 AM", "04:45:00 PM", "Present", false, 0, System.DateTime.Now, true, System.DateTime.Now },
                    { "EMP001", System.DateTime.Today.AddDays(-6), "09:00:00 AM", "05:00:00 PM", "Present", false, 0, System.DateTime.Now, true, System.DateTime.Now }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AttendanceRecords",
                keyColumn: "AttendanceId",
                keyValues: new object[] { 1, 2, 3, 4, 5, 6, 7 });
        }
    }
}

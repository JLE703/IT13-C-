using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                // Check if data already exists
                if (context.AttendanceRecords.Any())
                {
                    return; // Database has been seeded
                }

                // Create sample employees if they don't exist
                var employees = new List<Employee>
                {
                    new Employee
                    {
                        EmployeeId = "EMP001",
                        FirstName = "John",
                        LastName = "Lee",
                        Email = "johnlee11@gmail.com",
                        Position = "Software Engineer",
                        Department = "IT",
                        EmploymentType = "Full-Time",
                        WorkSchedule = "9-5",
                        JoiningDate = DateTime.Today.AddYears(-2),
                        IsActive = true
                    },
                    new Employee
                    {
                        EmployeeId = "EMP002",
                        FirstName = "Kent",
                        LastName = "Smith",
                        Email = "kent@gmail.com",
                        Position = "Project Manager",
                        Department = "Management",
                        EmploymentType = "Full-Time",
                        WorkSchedule = "9-5",
                        JoiningDate = DateTime.Today.AddYears(-1),
                        IsActive = true
                    }
                };

                foreach (var employee in employees)
                {
                    if (!context.Employees.Any(e => e.EmployeeId == employee.EmployeeId))
                    {
                        context.Employees.Add(employee);
                    }
                }

                context.SaveChanges();

                // Create sample attendance records
                var attendanceRecords = new List<AttendanceRecord>
                {
                    new AttendanceRecord
                    {
                        EmployeeId = "EMP001",
                        AttendanceDate = DateTime.Today,
                        TimeIn = "09:00:00 AM",
                        TimeOut = "05:00:00 PM",
                        Status = "Present",
                        IsLate = false,
                        LateMinutes = 0,
                        CreatedDate = DateTime.Now,
                        IsVerified = true,
                        VerifiedDate = DateTime.Now
                    },
                    new AttendanceRecord
                    {
                        EmployeeId = "EMP001",
                        AttendanceDate = DateTime.Today.AddDays(-1),
                        TimeIn = "09:15:00 AM",
                        TimeOut = "05:00:00 PM",
                        Status = "Late",
                        IsLate = true,
                        LateMinutes = 15,
                        CreatedDate = DateTime.Now,
                        IsVerified = true,
                        VerifiedDate = DateTime.Now
                    },
                    new AttendanceRecord
                    {
                        EmployeeId = "EMP001",
                        AttendanceDate = DateTime.Today.AddDays(-2),
                        TimeIn = "09:00:00 AM",
                        TimeOut = null,
                        Status = "Present",
                        IsLate = false,
                        LateMinutes = 0,
                        CreatedDate = DateTime.Now,
                        IsVerified = false,
                        VerifiedDate = null
                    },
                    new AttendanceRecord
                    {
                        EmployeeId = "EMP001",
                        AttendanceDate = DateTime.Today.AddDays(-3),
                        TimeIn = null,
                        TimeOut = null,
                        Status = "Absent",
                        IsLate = false,
                        LateMinutes = 0,
                        CreatedDate = DateTime.Now,
                        IsVerified = false,
                        VerifiedDate = null
                    },
                    new AttendanceRecord
                    {
                        EmployeeId = "EMP001",
                        AttendanceDate = DateTime.Today.AddDays(-4),
                        TimeIn = "09:30:00 AM",
                        TimeOut = "05:15:00 PM",
                        Status = "Late",
                        IsLate = true,
                        LateMinutes = 30,
                        CreatedDate = DateTime.Now,
                        IsVerified = true,
                        VerifiedDate = DateTime.Now
                    },
                    new AttendanceRecord
                    {
                        EmployeeId = "EMP001",
                        AttendanceDate = DateTime.Today.AddDays(-5),
                        TimeIn = "08:45:00 AM",
                        TimeOut = "04:45:00 PM",
                        Status = "Present",
                        IsLate = false,
                        LateMinutes = 0,
                        CreatedDate = DateTime.Now,
                        IsVerified = true,
                        VerifiedDate = DateTime.Now
                    },
                    new AttendanceRecord
                    {
                        EmployeeId = "EMP001",
                        AttendanceDate = DateTime.Today.AddDays(-6),
                        TimeIn = "09:00:00 AM",
                        TimeOut = "05:00:00 PM",
                        Status = "Present",
                        IsLate = false,
                        LateMinutes = 0,
                        CreatedDate = DateTime.Now,
                        IsVerified = true,
                        VerifiedDate = DateTime.Now
                    }
                };

                foreach (var record in attendanceRecords)
                {
                    if (!context.AttendanceRecords.Any(a => a.EmployeeId == record.EmployeeId && a.AttendanceDate == record.AttendanceDate))
                    {
                        context.AttendanceRecords.Add(record);
                    }
                }

                context.SaveChanges();
            }
        }
    }
}

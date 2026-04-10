using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ASD.Data;
using ASD.Models;

class Program
{
    static async Task Main(string[] args)
    {
        var contextFactory = new ApplicationDbContextFactory();
        using (var context = contextFactory.CreateDbContext())
        {
            try
            {
                Console.WriteLine("Starting test data insertion...");

                // Check existing employees
                var employeeCount = await context.Employees.CountAsync();
                Console.WriteLine($"Current employees: {employeeCount}");

                // Get or create test employees
                var employees = await context.Employees.ToListAsync();
                if (employees.Count == 0)
                {
                    Console.WriteLine("Creating test employees...");
                    var testEmployees = new List<Employee>
                    {
                        new Employee { EmployeeId = "EMP001", FirstName = "John", LastName = "Lee", Email = "john@example.com", Position = "Developer", Department = "IT", EmploymentType = "Full-Time", WorkSchedule = "9-5", JoiningDate = DateTime.Today, IsActive = true, CreatedDate = DateTime.Now },
                        new Employee { EmployeeId = "EMP002", FirstName = "Jane", LastName = "Smith", Email = "jane@example.com", Position = "Manager", Department = "HR", EmploymentType = "Full-Time", WorkSchedule = "9-5", JoiningDate = DateTime.Today, IsActive = true, CreatedDate = DateTime.Now },
                        new Employee { EmployeeId = "EMP003", FirstName = "Mike", LastName = "Johnson", Email = "mike@example.com", Position = "Analyst", Department = "Finance", EmploymentType = "Full-Time", WorkSchedule = "9-5", JoiningDate = DateTime.Today, IsActive = true, CreatedDate = DateTime.Now },
                        new Employee { EmployeeId = "EMP004", FirstName = "Sarah", LastName = "Williams", Email = "sarah@example.com", Position = "Designer", Department = "IT", EmploymentType = "Full-Time", WorkSchedule = "9-5", JoiningDate = DateTime.Today, IsActive = true, CreatedDate = DateTime.Now },
                        new Employee { EmployeeId = "EMP005", FirstName = "Tom", LastName = "Brown", Email = "tom@example.com", Position = "Executive", Department = "Marketing", EmploymentType = "Full-Time", WorkSchedule = "9-5", JoiningDate = DateTime.Today, IsActive = true, CreatedDate = DateTime.Now }
                    };
                    context.Employees.AddRange(testEmployees);
                    await context.SaveChangesAsync();
                    employees = testEmployees;
                    Console.WriteLine($"Created {employees.Count} test employees");
                }

                // Clear existing attendance records
                var existingRecords = await context.AttendanceRecords.ToListAsync();
                if (existingRecords.Count > 0)
                {
                    context.AttendanceRecords.RemoveRange(existingRecords);
                    await context.SaveChangesAsync();
                    Console.WriteLine("Cleared existing attendance records");
                }

                // Insert test attendance data for last 7 days
                var attendanceRecords = new List<AttendanceRecord>();
                var startDate = DateTime.Today.AddDays(-6);
                var endDate = DateTime.Today;

                for (var date = startDate; date <= endDate; date = date.AddDays(1))
                {
                    var dayOfWeek = (int)date.DayOfWeek;
                    var isWeekend = dayOfWeek == 0 || dayOfWeek == 6;

                    if (!isWeekend)
                    {
                        for (int i = 0; i < employees.Count; i++)
                        {
                            var employee = employees[i];
                            var status = i % 5 == 0 ? "Absent" : (i % 4 == 0 ? "Late" : "Present");
                            var isLate = i % 4 == 0;
                            var lateMinutes = isLate ? 15 : 0;

                            var record = new AttendanceRecord
                            {
                                EmployeeId = employee.EmployeeId,
                                AttendanceDate = date,
                                TimeIn = date.AddHours(9),
                                TimeOut = date.AddHours(17),
                                Status = status,
                                IsLate = isLate,
                                LateMinutes = lateMinutes,
                                CreatedDate = DateTime.Now
                            };
                            attendanceRecords.Add(record);
                        }
                    }
                }

                context.AttendanceRecords.AddRange(attendanceRecords);
                await context.SaveChangesAsync();
                Console.WriteLine($"Inserted {attendanceRecords.Count} attendance records");

                // Verify data
                var totalRecords = await context.AttendanceRecords.CountAsync();
                Console.WriteLine($"Total attendance records in database: {totalRecords}");

                var recordsByDate = await context.AttendanceRecords
                    .GroupBy(a => a.AttendanceDate)
                    .Select(g => new { Date = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Date)
                    .ToListAsync();

                Console.WriteLine("\nRecords by date:");
                foreach (var item in recordsByDate)
                {
                    Console.WriteLine($"  {item.Date:yyyy-MM-dd}: {item.Count} records");
                }

                Console.WriteLine("\nTest data insertion completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
    }
}

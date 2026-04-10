using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public class ChartDataService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public ChartDataService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        /// <summary>
        /// Get attendance trend data with optional filtering
        /// </summary>
        public async Task<(string[] Labels, int[] PresentData, int[] LateData, int[] AbsentData)> GetAttendanceTrendAsync(string? department = null, int days = 7)
        {
            try
            {
                Console.WriteLine($"[CHART_DATA] GetAttendanceTrendAsync called - Department: {department}, Days: {days}");
                
                using (var context = _contextFactory.CreateDbContext())
                {
                    // Check total records in database
                    var totalRecords = await context.AttendanceRecords.CountAsync();
                    Console.WriteLine($"[CHART_DATA] Total AttendanceRecords in database: {totalRecords}");
                    
                    var labels = new string[days];
                    var presentData = new int[days];
                    var lateData = new int[days];
                    var absentData = new int[days];

                    if (days == 30)
                    {
                        var firstDayOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                        var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

                        Console.WriteLine($"[CHART_DATA] Month range: {firstDayOfMonth:yyyy-MM-dd} to {lastDayOfMonth:yyyy-MM-dd}");

                        var records = await context.AttendanceRecords
                            .Where(a => a.AttendanceDate >= firstDayOfMonth && a.AttendanceDate <= lastDayOfMonth)
                            .ToListAsync();

                        Console.WriteLine($"[CHART_DATA] Records in month: {records.Count}");

                        if (!string.IsNullOrEmpty(department) && department != "All")
                        {
                            var employeeIds = await context.Employees
                                .Where(e => e.Department == department)
                                .Select(e => e.EmployeeId)
                                .ToListAsync();

                            records = records.Where(a => employeeIds.Contains(a.EmployeeId)).ToList();
                        }

                        for (int i = 0; i < days; i++)
                        {
                            var date = firstDayOfMonth.AddDays(i);
                            labels[i] = date.ToString("MMM dd");

                            var dayRecords = records.Where(a => a.AttendanceDate == date).ToList();

                            presentData[i] = dayRecords.Count(a => a.Status == "Present");
                            lateData[i] = dayRecords.Count(a => a.IsLate);
                            absentData[i] = dayRecords.Count(a => a.Status == "Absent");
                        }
                    }
                    else
                    {
                        // Get data for specified number of days
                        for (int i = days - 1; i >= 0; i--)
                        {
                            var date = DateTime.Today.AddDays(-i);
                            labels[days - 1 - i] = date.ToString("ddd");

                            Console.WriteLine($"[CHART_DATA] Querying for date: {date:yyyy-MM-dd}");

                            var dayRecords = await context.AttendanceRecords
                                .Where(a => a.AttendanceDate == date)
                                .ToListAsync();

                            Console.WriteLine($"[CHART_DATA] Records for {date:yyyy-MM-dd}: {dayRecords.Count}");

                            // Filter by department if specified
                            if (!string.IsNullOrEmpty(department) && department != "All")
                            {
                                var employeeIds = await context.Employees
                                    .Where(e => e.Department == department)
                                    .Select(e => e.EmployeeId)
                                    .ToListAsync();

                                dayRecords = dayRecords.Where(a => employeeIds.Contains(a.EmployeeId)).ToList();
                            }

                            presentData[days - 1 - i] = dayRecords.Count(a => a.Status == "Present");
                            lateData[days - 1 - i] = dayRecords.Count(a => a.IsLate);
                            absentData[days - 1 - i] = dayRecords.Count(a => a.Status == "Absent");
                            
                            Console.WriteLine($"[CHART_DATA] {date:ddd} - Present: {presentData[days - 1 - i]}, Late: {lateData[days - 1 - i]}, Absent: {absentData[days - 1 - i]}");
                        }
                    }

                    Console.WriteLine($"[CHART_DATA] Final Attendance Trend - Department: {department ?? "All"}, Days: {days}");
                    Console.WriteLine($"[CHART_DATA] Labels: {string.Join(", ", labels)}");
                    Console.WriteLine($"[CHART_DATA] Present Data: {string.Join(", ", presentData)}");
                    Console.WriteLine($"[CHART_DATA] Late Data: {string.Join(", ", lateData)}");
                    Console.WriteLine($"[CHART_DATA] Absent Data: {string.Join(", ", absentData)}");

                    return (labels, presentData, lateData, absentData);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CHART_DATA] ERROR getting attendance trend: {ex.Message}");
                Console.WriteLine($"[CHART_DATA] Stack trace: {ex.StackTrace}");
                return (new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" }, 
                        new[] { 0, 0, 0, 0, 0, 0, 0 }, 
                        new[] { 0, 0, 0, 0, 0, 0, 0 },
                        new[] { 0, 0, 0, 0, 0, 0, 0 });
            }
        }

        /// <summary>
        /// Get department distribution data with optional status filter
        /// </summary>
        public async Task<(string[] Labels, int[] Data)> GetDepartmentDistributionAsync(string? statusFilter = null)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    var today = DateTime.Today;
                    var query = context.Employees.AsQueryable();

                    // Filter by status if specified
                    if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
                    {
                        var employeeIds = await context.AttendanceRecords
                            .Where(a => a.AttendanceDate == today && a.Status == statusFilter)
                            .Select(a => a.EmployeeId)
                            .ToListAsync();

                        query = query.Where(e => employeeIds.Contains(e.EmployeeId));
                    }

                    var departments = await query
                        .GroupBy(e => e.Department)
                        .Select(g => new { Department = g.Key, Count = g.Count() })
                        .OrderByDescending(x => x.Count)
                        .ToListAsync();

                    var labels = departments.Select(d => d.Department ?? "Unassigned").ToArray();
                    var data = departments.Select(d => d.Count).ToArray();

                    Console.WriteLine($"[CHART_DATA] Department Distribution - Status: {statusFilter ?? "All"}, Departments: {string.Join(", ", labels)}");
                    Console.WriteLine($"[CHART_DATA] Department Counts: {string.Join(", ", data)}");

                    return (labels, data);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CHART_DATA] Error getting department distribution: {ex.Message}");
                return (new[] { "IT", "HR", "Finance", "Marketing", "Operations" }, 
                        new[] { 35, 15, 20, 18, 37 });
            }
        }

        /// <summary>
        /// Get attendance status distribution with time range filtering
        /// </summary>
        public async Task<(string[] Labels, int[] Data)> GetStatusDistributionAsync(string timeRange = "today")
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    DateTime startDate;
                    DateTime endDate = DateTime.Today;

                    // Determine date range based on timeRange parameter
                    switch (timeRange?.ToLower())
                    {
                        case "week":
                            startDate = DateTime.Today.AddDays(-7);
                            break;
                        case "month":
                            startDate = DateTime.Today.AddDays(-30);
                            break;
                        case "today":
                        default:
                            startDate = DateTime.Today;
                            break;
                    }

                    // Get all records within the date range
                    var records = await context.AttendanceRecords
                        .Where(a => a.AttendanceDate >= startDate && a.AttendanceDate <= endDate)
                        .ToListAsync();

                    var totalEmployees = await context.Employees.CountAsync();
                    
                    // Count each status
                    var presentCount = records.Count(a => a.Status == "Present");
                    var lateCount = records.Count(a => a.IsLate);
                    var absentCount = records.Count(a => a.Status == "Absent");
                    var onLeaveCount = records.Count(a => a.Status == "On Leave");

                    var labels = new[] { "Present", "Late", "Absent", "On Leave" };
                    var data = new[] { presentCount, lateCount, absentCount, onLeaveCount };

                    Console.WriteLine($"[CHART_DATA] Status Distribution ({timeRange}) - Present: {presentCount}, Late: {lateCount}, Absent: {absentCount}, On Leave: {onLeaveCount}");
                    Console.WriteLine($"[CHART_DATA] Date Range: {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}, Total Records: {records.Count}");

                    return (labels, data);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CHART_DATA] Error getting status distribution: {ex.Message}");
                return (new[] { "Present", "Late", "Absent", "On Leave" }, 
                        new[] { 0, 0, 0, 0 });
            }
        }

        /// <summary>
        /// Get employee attendance history for a specific employee
        /// </summary>
        public async Task<(string[] Labels, int[] AttendanceData)> GetEmployeeAttendanceHistoryAsync(string employeeId, int days = 30)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    var records = await context.AttendanceRecords
                        .Where(a => a.EmployeeId == employeeId && 
                                   a.AttendanceDate >= DateTime.Today.AddDays(-days))
                        .OrderBy(a => a.AttendanceDate)
                        .ToListAsync();

                    var labels = records.Select(r => r.AttendanceDate?.ToString("MMM dd") ?? "N/A").ToArray();
                    var data = records.Select(r => r.Status == "Present" ? 1 : 0).ToArray();

                    Console.WriteLine($"[CHART_DATA] Employee {employeeId} History - {records.Count} records");

                    return (labels, data);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CHART_DATA] Error getting employee attendance history: {ex.Message}");
                return (new string[0], new int[0]);
            }
        }

        /// <summary>
        /// Get monthly attendance statistics
        /// </summary>
        public async Task<(string[] Labels, int[] PresentData, int[] LateData, int[] AbsentData)> GetMonthlyAttendanceAsync()
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    var currentMonth = DateTime.Today.Month;
                    var currentYear = DateTime.Today.Year;

                    var monthRecords = await context.AttendanceRecords
                        .Where(a => a.AttendanceDate.HasValue && 
                                   a.AttendanceDate.Value.Month == currentMonth && 
                                   a.AttendanceDate.Value.Year == currentYear)
                        .ToListAsync();

                    var groupedByDate = monthRecords
                        .GroupBy(a => a.AttendanceDate?.Date)
                        .OrderBy(g => g.Key)
                        .ToList();

                    var labels = groupedByDate.Select(g => g.Key?.ToString("MMM dd") ?? "N/A").ToArray();
                    var presentData = groupedByDate.Select(g => g.Count(a => a.Status == "Present")).ToArray();
                    var lateData = groupedByDate.Select(g => g.Count(a => a.IsLate)).ToArray();
                    var absentData = groupedByDate.Select(g => g.Count(a => a.Status == "Absent")).ToArray();

                    Console.WriteLine($"[CHART_DATA] Monthly Attendance - {labels.Length} days with data");

                    return (labels, presentData, lateData, absentData);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CHART_DATA] Error getting monthly attendance: {ex.Message}");
                return (new string[0], new int[0], new int[0], new int[0]);
            }
        }

        /// <summary>
        /// Get department-wise attendance statistics with time range filtering
        /// </summary>
        public async Task<(string[] Labels, int[] PresentData, int[] LateData)> GetDepartmentAttendanceAsync(string timeRange = "today")
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    var today = DateTime.Today;
                    DateTime startDate = timeRange switch
                    {
                        "week" => today.AddDays(-(int)today.DayOfWeek),
                        "month" => new DateTime(today.Year, today.Month, 1),
                        _ => today.AddDays(-7) // Default to last 7 days instead of just today
                    };

                    var departmentStats = await context.AttendanceRecords
                        .Where(a => a.AttendanceDate >= startDate && a.AttendanceDate <= today)
                        .GroupBy(a => context.Employees
                            .Where(e => e.EmployeeId == a.EmployeeId)
                            .Select(e => e.Department)
                            .FirstOrDefault() ?? "Unassigned")
                        .Select(g => new
                        {
                            Department = g.Key,
                            Present = g.Count(a => a.Status == "Present"),
                            Late = g.Count(a => a.IsLate)
                        })
                        .OrderBy(x => x.Department)
                        .ToListAsync();

                    var labels = departmentStats.Select(d => d.Department).ToArray();
                    var presentData = departmentStats.Select(d => d.Present).ToArray();
                    var lateData = departmentStats.Select(d => d.Late).ToArray();

                    Console.WriteLine($"[CHART_DATA] Department Attendance - {labels.Length} departments, Time Range: {timeRange}");
                    Console.WriteLine($"[CHART_DATA] Labels: {string.Join(", ", labels)}");
                    Console.WriteLine($"[CHART_DATA] Present data: {string.Join(", ", presentData)}");
                    Console.WriteLine($"[CHART_DATA] Late data: {string.Join(", ", lateData)}");

                    return (labels, presentData, lateData);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CHART_DATA] Error getting department attendance: {ex.Message}");
                return (new string[0], new int[0], new int[0]);
            }
        }

        /// <summary>
        /// Get all available departments for filtering
        /// </summary>
        public async Task<List<string>> GetAvailableDepartmentsAsync()
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    var departments = await context.Employees
                        .Select(e => e.Department)
                        .Distinct()
                        .Where(d => !string.IsNullOrEmpty(d))
                        .OrderBy(d => d)
                        .ToListAsync();

                    var result = new List<string> { "All" };
                    result.AddRange(departments.Where(d => d != null).Cast<string>());
                    Console.WriteLine($"[CHART_DATA] Available departments: {string.Join(", ", result)}");
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CHART_DATA] Error getting available departments: {ex.Message}");
                return new List<string> { "All", "IT", "HR", "Finance", "Marketing", "Operations" };
            }
        }

        /// <summary>
        /// Get leave statistics
        /// </summary>
        public async Task<(string[] Labels, int[] Data)> GetLeaveStatisticsAsync()
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    var leaveStats = await context.LeaveRequests
                        .GroupBy(l => l.LeaveType)
                        .Select(g => new { LeaveType = g.Key, Count = g.Count() })
                        .OrderByDescending(x => x.Count)
                        .ToListAsync();

                    var labels = leaveStats.Select(l => l.LeaveType ?? "Other").ToArray();
                    var data = leaveStats.Select(l => l.Count).ToArray();

                    Console.WriteLine($"[CHART_DATA] Leave Statistics - {labels.Length} leave types");

                    return (labels, data);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CHART_DATA] Error getting leave statistics: {ex.Message}");
                return (new string[0], new int[0]);
            }
        }
    }
}

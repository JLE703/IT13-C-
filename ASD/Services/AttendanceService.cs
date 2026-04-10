using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public class AttendanceService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public AttendanceService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // Get all attendance records
        public async Task<List<AttendanceRecord>> GetAllAttendanceAsync()
        {
            try
            {
                Console.WriteLine($"[GET_ALL_ATTENDANCE] ===== START =====");
                using (var context = _contextFactory.CreateDbContext())
                {
                    Console.WriteLine($"[GET_ALL_ATTENDANCE] DbContext created");
                    var records = await context.AttendanceRecords.ToListAsync();
                    Console.WriteLine($"[GET_ALL_ATTENDANCE] Query executed, found {records.Count} records");
                    
                    foreach (var record in records.Take(3))
                    {
                        Console.WriteLine($"[GET_ALL_ATTENDANCE] - Record ID: {record.AttendanceId}, Employee: {record.EmployeeId}, Date: {record.AttendanceDate:yyyy-MM-dd}");
                    }
                    
                    return records;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GET_ALL_ATTENDANCE] ===== ERROR =====");
                Console.WriteLine($"[GET_ALL_ATTENDANCE] Exception Type: {ex.GetType().FullName}");
                Console.WriteLine($"[GET_ALL_ATTENDANCE] Message: {ex.Message}");
                Console.WriteLine($"[GET_ALL_ATTENDANCE] StackTrace: {ex.StackTrace}");
                return new List<AttendanceRecord>();
            }
        }

        // Get attendance by date
        public async Task<List<AttendanceRecord>> GetAttendanceByDateAsync(DateTime date)
        {
            try
            {
                var dateOnly = date.Date;
                Console.WriteLine($"[GET_ATTENDANCE_BY_DATE] Querying for date: {dateOnly:yyyy-MM-dd}");
                
                using (var context = _contextFactory.CreateDbContext())
                {
                    var records = await context.AttendanceRecords
                        .Where(a => a.AttendanceDate == dateOnly)
                        .ToListAsync();
                    
                    Console.WriteLine($"[GET_ATTENDANCE_BY_DATE] Found {records.Count} records");
                    foreach (var record in records)
                    {
                        Console.WriteLine($"[GET_ATTENDANCE_BY_DATE] - Employee: {record.EmployeeId}, Date: {record.AttendanceDate:yyyy-MM-dd}, Status: {record.Status}");
                    }
                    
                    return records;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GET_ATTENDANCE_BY_DATE] Error: {ex.GetType().FullName} - {ex.Message}");
                Console.WriteLine($"[GET_ATTENDANCE_BY_DATE] StackTrace: {ex.StackTrace}");
                return new List<AttendanceRecord>();
            }
        }

        // Get attendance by employee
        public async Task<List<AttendanceRecord>> GetAttendanceByEmployeeAsync(string employeeId)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    return await context.AttendanceRecords
                        .Where(a => a.EmployeeId == employeeId)
                        .OrderByDescending(a => a.AttendanceDate)
                        .ToListAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting employee attendance: {ex.Message}");
                return new List<AttendanceRecord>();
            }
        }

        // Create attendance record
        public async Task<AttendanceRecord?> CreateAttendanceAsync(AttendanceRecord record)
        {
            try
            {
                Console.WriteLine($"[CREATE_ATTENDANCE] ===== START =====");
                Console.WriteLine($"[CREATE_ATTENDANCE] Employee ID: {record.EmployeeId}");
                Console.WriteLine($"[CREATE_ATTENDANCE] Date: {record.AttendanceDate:yyyy-MM-dd}");
                Console.WriteLine($"[CREATE_ATTENDANCE] Status: {record.Status}");
                Console.WriteLine($"[CREATE_ATTENDANCE] Time In: {record.TimeIn}");
                Console.WriteLine($"[CREATE_ATTENDANCE] Time Out: {record.TimeOut}");
                
                using (var context = _contextFactory.CreateDbContext())
                {
                    // Verify employee exists
                    var employeeExists = await context.Employees
                        .AnyAsync(e => e.EmployeeId == record.EmployeeId);
                    Console.WriteLine($"[CREATE_ATTENDANCE] Employee exists: {employeeExists}");
                    
                    if (!employeeExists)
                    {
                        Console.WriteLine($"[CREATE_ATTENDANCE] ERROR: Employee {record.EmployeeId} not found!");
                        return null;
                    }
                    
                    context.AttendanceRecords.Add(record);
                    int changes = await context.SaveChangesAsync();
                    Console.WriteLine($"[CREATE_ATTENDANCE] ===== SUCCESS =====");
                    Console.WriteLine($"[CREATE_ATTENDANCE] Changes saved: {changes}");
                }
                return record;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CREATE_ATTENDANCE] ===== EXCEPTION =====");
                Console.WriteLine($"[CREATE_ATTENDANCE] Type: {ex.GetType().FullName}");
                Console.WriteLine($"[CREATE_ATTENDANCE] Message: {ex.Message}");
                
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"[CREATE_ATTENDANCE] InnerException Type: {ex.InnerException.GetType().FullName}");
                    Console.WriteLine($"[CREATE_ATTENDANCE] InnerException Message: {ex.InnerException.Message}");
                    
                    if (ex.InnerException.InnerException != null)
                    {
                        Console.WriteLine($"[CREATE_ATTENDANCE] InnerInnerException: {ex.InnerException.InnerException.Message}");
                    }
                }
                
                Console.WriteLine($"[CREATE_ATTENDANCE] StackTrace: {ex.StackTrace}");
                return null;
            }
        }

        // Update attendance record
        public async Task<AttendanceRecord?> UpdateAttendanceAsync(AttendanceRecord record)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    context.AttendanceRecords.Update(record);
                    await context.SaveChangesAsync();
                }
                return record;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating attendance record: {ex.Message}");
                return null;
            }
        }

        // Get attendance statistics
        public async Task<AttendanceStats> GetAttendanceStatsAsync()
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    var today = DateTime.Today;
                    var todayRecords = await context.AttendanceRecords
                        .Where(a => a.AttendanceDate == today)
                        .ToListAsync();

                    var totalEmployees = await context.Employees.CountAsync();
                    var presentToday = todayRecords.Count(a => a.Status == "Present");
                    var lateToday = todayRecords.Count(a => a.IsLate);
                    var absentToday = totalEmployees - todayRecords.Count();

                    return new AttendanceStats
                    {
                        TotalEmployees = totalEmployees,
                        PresentToday = presentToday,
                        LateToday = lateToday,
                        AbsentToday = absentToday,
                        OnLeaveToday = 0,
                        PresentPercentageToday = totalEmployees > 0 ? (presentToday * 100m) / totalEmployees : 0,
                        LatePercentageToday = totalEmployees > 0 ? (lateToday * 100m) / totalEmployees : 0,
                        AbsentPercentageToday = totalEmployees > 0 ? (absentToday * 100m) / totalEmployees : 0,
                        LeavePercentageToday = 0
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting attendance stats: {ex.Message}");
                return new AttendanceStats();
            }
        }
    }
}

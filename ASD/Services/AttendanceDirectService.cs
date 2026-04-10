using ASD.Models;
using Microsoft.EntityFrameworkCore;
using ASD.Data;

namespace ASD.Services
{
    public class AttendanceDirectService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public AttendanceDirectService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        /// <summary>
        /// Get all attendance records using raw SQL to bypass EF Core issues
        /// </summary>
        public async Task<List<AttendanceRecord>> GetAllAttendanceRecordsAsync()
        {
            try
            {
                Console.WriteLine("[AttendanceDirectService] Getting all attendance records...");
                
                using (var context = _contextFactory.CreateDbContext())
                {
                    // Use raw SQL to query directly
                    var records = await context.AttendanceRecords
                        .FromSqlRaw(@"
                            SELECT 
                                AttendanceId,
                                EmployeeId,
                                AttendanceDate,
                                TimeIn,
                                TimeOut,
                                Status,
                                IsLate,
                                LateMinutes,
                                CreatedDate
                            FROM AttendanceRecords
                            ORDER BY AttendanceDate DESC
                        ")
                        .AsNoTracking()
                        .ToListAsync();

                    Console.WriteLine($"[AttendanceDirectService] Retrieved {records.Count} records");
                    return records;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AttendanceDirectService] ERROR: {ex.Message}");
                Console.WriteLine($"[AttendanceDirectService] StackTrace: {ex.StackTrace}");
                return new List<AttendanceRecord>();
            }
        }

        /// <summary>
        /// Get attendance records for a specific date
        /// </summary>
        public async Task<List<AttendanceRecord>> GetAttendanceByDateAsync(DateTime date)
        {
            try
            {
                Console.WriteLine($"[AttendanceDirectService] Getting records for date: {date:yyyy-MM-dd}");
                
                using (var context = _contextFactory.CreateDbContext())
                {
                    var records = await context.AttendanceRecords
                        .FromSqlRaw(@"
                            SELECT 
                                AttendanceId,
                                EmployeeId,
                                AttendanceDate,
                                TimeIn,
                                TimeOut,
                                Status,
                                IsLate,
                                LateMinutes,
                                CreatedDate
                            FROM AttendanceRecords
                            WHERE CAST(AttendanceDate AS DATE) = CAST({0} AS DATE)
                            ORDER BY AttendanceDate DESC
                        ", date)
                        .AsNoTracking()
                        .ToListAsync();

                    Console.WriteLine($"[AttendanceDirectService] Retrieved {records.Count} records for date {date:yyyy-MM-dd}");
                    return records;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AttendanceDirectService] ERROR: {ex.Message}");
                return new List<AttendanceRecord>();
            }
        }

        /// <summary>
        /// Get attendance count
        /// </summary>
        public async Task<int> GetAttendanceCountAsync()
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    var count = await context.AttendanceRecords.CountAsync();
                    Console.WriteLine($"[AttendanceDirectService] Total attendance records: {count}");
                    return count;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AttendanceDirectService] ERROR getting count: {ex.Message}");
                return 0;
            }
        }
    }
}

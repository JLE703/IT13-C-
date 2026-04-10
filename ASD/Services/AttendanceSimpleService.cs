using ASD.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ASD.Services
{
    public class AttendanceSimpleService
    {
        private readonly string _connectionString;

        public AttendanceSimpleService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
            Console.WriteLine($"[AttendanceSimpleService] Connection string: {_connectionString}");
        }

        /// <summary>
        /// Get all attendance records using direct SQL
        /// </summary>
        public async Task<List<AttendanceRecord>> GetAllAttendanceRecordsAsync()
        {
            var records = new List<AttendanceRecord>();

            try
            {
                Console.WriteLine("[AttendanceSimpleService] Connecting to database...");
                
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    Console.WriteLine("[AttendanceSimpleService] Connection opened successfully");

                    string query = @"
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
                    ";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.CommandTimeout = 30;
                        
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            Console.WriteLine("[AttendanceSimpleService] Reading records from database...");
                            
                            while (await reader.ReadAsync())
                            {
                                var record = new AttendanceRecord
                                {
                                    AttendanceId = reader.GetInt32(0),
                                    EmployeeId = reader.GetString(1),
                                    AttendanceDate = reader.GetDateTime(2),
                                    TimeIn = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                    TimeOut = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                    Status = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                    IsLate = reader.GetBoolean(6),
                                    LateMinutes = reader.GetInt32(7),
                                    CreatedDate = reader.IsDBNull(8) ? DateTime.Now : reader.GetDateTime(8)
                                };
                                
                                records.Add(record);
                            }
                        }
                    }
                }

                Console.WriteLine($"[AttendanceSimpleService] Successfully retrieved {records.Count} records");
                return records;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AttendanceSimpleService] ERROR: {ex.GetType().FullName}");
                Console.WriteLine($"[AttendanceSimpleService] Message: {ex.Message}");
                Console.WriteLine($"[AttendanceSimpleService] StackTrace: {ex.StackTrace}");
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
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string query = "SELECT COUNT(*) FROM AttendanceRecords";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        var result = await command.ExecuteScalarAsync();
                        var count = result != null ? (int)result : 0;
                        Console.WriteLine($"[AttendanceSimpleService] Total records: {count}");
                        return count;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AttendanceSimpleService] ERROR getting count: {ex.Message}");
                return 0;
            }
        }
    }
}

using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public class LeaveRequestService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public LeaveRequestService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // Get all leave requests
        public async Task<List<LeaveRequest>> GetAllLeaveRequestsAsync()
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    return await context.LeaveRequests.ToListAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting leave requests: {ex.Message}");
                return new List<LeaveRequest>();
            }
        }

        // Get upcoming leave requests (future dates)
        public async Task<List<LeaveRequest>> GetUpcomingLeaveRequestsAsync(int days = 30)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    var today = DateTime.Today;
                    var futureDate = today.AddDays(days);
                    
                    return await context.LeaveRequests
                        .Where(lr => lr.StartDate >= today && lr.StartDate <= futureDate)
                        .OrderBy(lr => lr.StartDate)
                        .ToListAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting upcoming leave requests: {ex.Message}");
                return new List<LeaveRequest>();
            }
        }

        // Get leave requests by status
        public async Task<List<LeaveRequest>> GetLeaveRequestsByStatusAsync(string status)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    return await context.LeaveRequests
                        .Where(lr => lr.Status == status)
                        .ToListAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting leave requests by status: {ex.Message}");
                return new List<LeaveRequest>();
            }
        }

        // Create leave request
        public async Task<LeaveRequest?> CreateLeaveRequestAsync(LeaveRequest leaveRequest)
        {
            try
            {
                Console.WriteLine($"[LEAVE_REQUEST_SERVICE] ===== CREATE LEAVE REQUEST START =====");
                Console.WriteLine($"[LEAVE_REQUEST_SERVICE] LeaveType: {leaveRequest.LeaveType}");
                Console.WriteLine($"[LEAVE_REQUEST_SERVICE] EmployeeId: {leaveRequest.EmployeeId}");
                Console.WriteLine($"[LEAVE_REQUEST_SERVICE] StartDate: {leaveRequest.StartDate:yyyy-MM-dd}");
                Console.WriteLine($"[LEAVE_REQUEST_SERVICE] EndDate: {leaveRequest.EndDate:yyyy-MM-dd}");
                Console.WriteLine($"[LEAVE_REQUEST_SERVICE] Reason: {leaveRequest.Reason}");
                Console.WriteLine($"[LEAVE_REQUEST_SERVICE] Status: {leaveRequest.Status}");
                Console.WriteLine($"[LEAVE_REQUEST_SERVICE] CreatedDate: {leaveRequest.CreatedDate}");
                
                using (var context = _contextFactory.CreateDbContext())
                {
                    Console.WriteLine($"[LEAVE_REQUEST_SERVICE] DbContext created");
                    context.LeaveRequests.Add(leaveRequest);
                    Console.WriteLine($"[LEAVE_REQUEST_SERVICE] LeaveRequest added to DbSet");
                    
                    int changes = await context.SaveChangesAsync();
                    Console.WriteLine($"[LEAVE_REQUEST_SERVICE] SaveChangesAsync completed: {changes} changes");
                    Console.WriteLine($"[LEAVE_REQUEST_SERVICE] LeaveRequestId assigned: {leaveRequest.LeaveRequestId}");
                    
                    if (changes > 0)
                    {
                        Console.WriteLine($"[LEAVE_REQUEST_SERVICE] ✓ Successfully saved {changes} record(s)");
                        Console.WriteLine($"[LEAVE_REQUEST_SERVICE] LeaveRequestId: {leaveRequest.LeaveRequestId}");
                        Console.WriteLine($"[LEAVE_REQUEST_SERVICE] EmployeeId: {leaveRequest.EmployeeId}");
                        
                        // Return the same object - it now has the ID from the database
                        Console.WriteLine($"[LEAVE_REQUEST_SERVICE] ===== CREATE LEAVE REQUEST SUCCESS =====");
                        Console.WriteLine($"[LEAVE_REQUEST_SERVICE] Returning LeaveRequest with ID: {leaveRequest.LeaveRequestId}");
                        return leaveRequest;
                    }
                    else
                    {
                        Console.WriteLine($"[LEAVE_REQUEST_SERVICE] ❌ SaveChangesAsync returned 0 changes");
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LEAVE_REQUEST_SERVICE] ===== CREATE LEAVE REQUEST ERROR =====");
                Console.WriteLine($"[LEAVE_REQUEST_SERVICE] Exception Type: {ex.GetType().FullName}");
                Console.WriteLine($"[LEAVE_REQUEST_SERVICE] Message: {ex.Message}");
                Console.WriteLine($"[LEAVE_REQUEST_SERVICE] StackTrace: {ex.StackTrace}");
                
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"[LEAVE_REQUEST_SERVICE] InnerException Type: {ex.InnerException.GetType().FullName}");
                    Console.WriteLine($"[LEAVE_REQUEST_SERVICE] InnerException Message: {ex.InnerException.Message}");
                    Console.WriteLine($"[LEAVE_REQUEST_SERVICE] InnerException StackTrace: {ex.InnerException.StackTrace}");
                }
                
                return null;
            }
        }

        // Update leave request
        public async Task<LeaveRequest?> UpdateLeaveRequestAsync(LeaveRequest leaveRequest)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    context.LeaveRequests.Update(leaveRequest);
                    await context.SaveChangesAsync();
                }
                return leaveRequest;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating leave request: {ex.Message}");
                return null;
            }
        }
    }
}

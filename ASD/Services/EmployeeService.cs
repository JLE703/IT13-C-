using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public class EmployeeService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public EmployeeService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
            Console.WriteLine("[EmployeeService] Constructor called - DbContextFactory initialized");
        }

        // Get all employees
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    return await context.Employees.ToListAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting employees: {ex.Message}");
                return new List<Employee>();
            }
        }

        // Get employee by ID
        public async Task<Employee?> GetEmployeeByIdAsync(string id)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    return await context.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting employee: {ex.Message}");
                return null;
            }
        }

        // Create new employee
        public async Task<Employee?> CreateEmployeeAsync(Employee? employee)
        {
            Console.WriteLine("[CREATE_EMPLOYEE] ===== METHOD CALLED =====");
            Console.WriteLine($"[CREATE_EMPLOYEE] Employee param is null: {employee == null}");
            
            try
            {
                if (employee == null)
                {
                    Console.WriteLine("[CREATE_EMPLOYEE] ERROR: Employee object is null");
                    return null;
                }

                Console.WriteLine($"[CREATE_EMPLOYEE] Employee ID: {employee.EmployeeId}");
                Console.WriteLine($"[CREATE_EMPLOYEE] First Name: {employee.FirstName}");
                Console.WriteLine($"[CREATE_EMPLOYEE] Last Name: {employee.LastName}");
                
                using (var context = _contextFactory.CreateDbContext())
                {
                    Console.WriteLine("[CREATE_EMPLOYEE] Adding to DbSet...");
#pragma warning disable CS8602
                    context.Employees.Add(employee!);
#pragma warning restore CS8602
                    Console.WriteLine("[CREATE_EMPLOYEE] Added to DbSet successfully");
                    
                    Console.WriteLine("[CREATE_EMPLOYEE] Calling SaveChangesAsync...");
                    int changes = await context.SaveChangesAsync();
                    Console.WriteLine($"[CREATE_EMPLOYEE] SaveChangesAsync returned: {changes} changes");
                }
                
                Console.WriteLine($"[CREATE_EMPLOYEE] ===== SUCCESS =====");
                return employee;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CREATE_EMPLOYEE] ===== EXCEPTION CAUGHT =====");
                Console.WriteLine($"[CREATE_EMPLOYEE] Exception Type: {ex.GetType().FullName}");
                Console.WriteLine($"[CREATE_EMPLOYEE] Message: {ex.Message}");
                Console.WriteLine($"[CREATE_EMPLOYEE] StackTrace: {ex.StackTrace}");
                
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"[CREATE_EMPLOYEE] InnerException Type: {ex.InnerException.GetType().FullName}");
                    Console.WriteLine($"[CREATE_EMPLOYEE] InnerException Message: {ex.InnerException.Message}");
                }
                
                Console.WriteLine($"[CREATE_EMPLOYEE] ===== RETURNING NULL =====");
                return null;
            }
        }

        // Update employee
        public async Task<Employee?> UpdateEmployeeAsync(Employee employee)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    context.Employees.Update(employee);
                    await context.SaveChangesAsync();
                }
                return employee;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating employee: {ex.Message}");
                return null;
            }
        }

        // Delete employee
        public async Task<bool> DeleteEmployeeAsync(string id)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    // First find employee by EmployeeId (string)
                    var employee = await context.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id);
                    if (employee == null)
                    {
                        Console.WriteLine($"[DELETE_EMPLOYEE] Employee not found: {id}");
                        return false;
                    }

                    Console.WriteLine($"[DELETE_EMPLOYEE] Starting deletion process for employee: {id}");

                    // Delete related attendance records
                    var attendanceRecords = await context.AttendanceRecords
                        .Where(a => a.EmployeeId == id)
                        .ToListAsync();
                    
                    if (attendanceRecords.Count > 0)
                    {
                        Console.WriteLine($"[DELETE_EMPLOYEE] Deleting {attendanceRecords.Count} attendance records");
                        foreach (var record in attendanceRecords)
                        {
                            context.AttendanceRecords.Remove(record);
                        }
                    }

                    // Delete related leave requests
                    var leaveRequests = await context.LeaveRequests
                        .Where(lr => lr.EmployeeId == id)
                        .ToListAsync();
                    
                    if (leaveRequests.Count > 0)
                    {
                        Console.WriteLine($"[DELETE_EMPLOYEE] Deleting {leaveRequests.Count} leave requests");
                        foreach (var lr in leaveRequests)
                        {
                            context.LeaveRequests.Remove(lr);
                        }
                    }

                    // Delete related payroll records
                    var payrolls = await context.Payrolls
                        .Where(p => p.EmployeeId == id)
                        .ToListAsync();
                    
                    if (payrolls.Count > 0)
                    {
                        Console.WriteLine($"[DELETE_EMPLOYEE] Deleting {payrolls.Count} payroll records");
                        foreach (var p in payrolls)
                        {
                            context.Payrolls.Remove(p);
                        }
                    }

                    // Delete related leave balance records
                    var leaveBalances = await context.LeaveBalances
                        .Where(lb => lb.EmployeeId == id)
                        .ToListAsync();
                    
                    if (leaveBalances.Count > 0)
                    {
                        Console.WriteLine($"[DELETE_EMPLOYEE] Deleting {leaveBalances.Count} leave balance records");
                        foreach (var lb in leaveBalances)
                        {
                            context.LeaveBalances.Remove(lb);
                        }
                    }

                    // Finally delete the employee
                    Console.WriteLine($"[DELETE_EMPLOYEE] Deleting employee record");
                    context.Employees.Remove(employee);
                    await context.SaveChangesAsync();
                    
                    Console.WriteLine($"[DELETE_EMPLOYEE] Employee {id} and all related records deleted successfully");
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DELETE_EMPLOYEE] Error deleting employee: {ex.Message}");
                Console.WriteLine($"[DELETE_EMPLOYEE] Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        // Search employees
        public async Task<List<Employee>> SearchEmployeesAsync(string searchTerm)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    return await context.Employees
                        .Where(e => e.EmployeeId.Contains(searchTerm) ||
                                   e.FirstName.Contains(searchTerm) || 
                                   e.LastName.Contains(searchTerm) || 
                                   e.Email.Contains(searchTerm))
                        .ToListAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching employees: {ex.Message}");
                return new List<Employee>();
            }
        }

        // Get employees by department
        public async Task<List<Employee>> GetEmployeesByDepartmentAsync(string department)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    return await context.Employees
                        .Where(e => e.Department == department)
                        .ToListAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting employees by department: {ex.Message}");
                return new List<Employee>();
            }
        }

        // Update employee employment type by name
        public async Task<bool> UpdateEmploymentTypeByNameAsync(string firstName, string lastName, string employmentType)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    var employee = await context.Employees
                        .FirstOrDefaultAsync(e => e.FirstName == firstName && e.LastName == lastName);
                    
                    if (employee == null)
                    {
                        Console.WriteLine($"[UPDATE_EMPLOYMENT_TYPE] Employee not found: {firstName} {lastName}");
                        return false;
                    }

                    employee.EmploymentType = employmentType;
                    await context.SaveChangesAsync();
                    
                    Console.WriteLine($"[UPDATE_EMPLOYMENT_TYPE] Updated {firstName} {lastName} to {employmentType}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UPDATE_EMPLOYMENT_TYPE] Error updating employment type: {ex.Message}");
                return false;
            }
        }
    }
}

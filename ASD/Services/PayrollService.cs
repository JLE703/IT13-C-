using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public class PayrollService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public PayrollService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        /// <summary>
        /// Get all payroll records
        /// </summary>
        public async Task<List<Payroll>> GetAllPayrollsAsync()
        {
            try
            {
                Console.WriteLine("[PAYROLL_SERVICE] Getting all payroll records...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var payrolls = await context.Payrolls
                        .OrderByDescending(p => p.CreatedDate)
                        .ThenByDescending(p => p.PayrollPeriod)
                        .ToListAsync();

                    Console.WriteLine($"[PAYROLL_SERVICE] Found {payrolls.Count} payroll records");
                    return payrolls;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PAYROLL_SERVICE] Error getting payrolls: {ex.Message}");
                return new List<Payroll>();
            }
        }

        /// <summary>
        /// Get payroll records for a specific employee
        /// </summary>
        public async Task<List<Payroll>> GetPayrollsByEmployeeAsync(string employeeId)
        {
            try
            {
                Console.WriteLine($"[PAYROLL_SERVICE] Getting payroll records for employee: {employeeId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var payrolls = await context.Payrolls
                        .Where(p => p.EmployeeId == employeeId)
                        .OrderByDescending(p => p.PayrollPeriod)
                        .ToListAsync();

                    Console.WriteLine($"[PAYROLL_SERVICE] Found {payrolls.Count} payroll records for {employeeId}");
                    return payrolls;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PAYROLL_SERVICE] Error getting payrolls for employee: {ex.Message}");
                return new List<Payroll>();
            }
        }

        /// <summary>
        /// Get payroll records for a specific period
        /// </summary>
        public async Task<List<Payroll>> GetPayrollsByPeriodAsync(string payrollPeriod)
        {
            try
            {
                Console.WriteLine($"[PAYROLL_SERVICE] Getting payroll records for period: {payrollPeriod}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var payrolls = await context.Payrolls
                        .Where(p => p.PayrollPeriod == payrollPeriod)
                        .OrderBy(p => p.EmployeeName)
                        .ToListAsync();

                    Console.WriteLine($"[PAYROLL_SERVICE] Found {payrolls.Count} payroll records for period {payrollPeriod}");
                    return payrolls;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PAYROLL_SERVICE] Error getting payrolls for period: {ex.Message}");
                return new List<Payroll>();
            }
        }

        /// <summary>
        /// Create a new payroll record
        /// </summary>
        public async Task<Payroll?> CreatePayrollAsync(Payroll payroll)
        {
            try
            {
                Console.WriteLine($"[PAYROLL_SERVICE] Creating payroll for employee: {payroll.EmployeeId}, Period: {payroll.PayrollPeriod}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    // Check if payroll already exists for this employee and period
                    var existing = await context.Payrolls
                        .FirstOrDefaultAsync(p => p.EmployeeId == payroll.EmployeeId && p.PayrollPeriod == payroll.PayrollPeriod);

                    if (existing != null)
                    {
                        Console.WriteLine($"[PAYROLL_SERVICE] Payroll already exists for {payroll.EmployeeId} in {payroll.PayrollPeriod}");
                        return null;
                    }

                    // Calculate net salary
                    payroll.NetSalary = payroll.BasicSalary + payroll.Allowances - payroll.Deductions - payroll.Tax;
                    payroll.CreatedDate = DateTime.Now;

                    context.Payrolls.Add(payroll);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[PAYROLL_SERVICE] Payroll created successfully with ID: {payroll.Id}");
                    return payroll;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PAYROLL_SERVICE] Error creating payroll: {ex.Message}");
                Console.WriteLine($"[PAYROLL_SERVICE] Stack trace: {ex.StackTrace}");
                return null;
            }
        }

        /// <summary>
        /// Update a payroll record
        /// </summary>
        public async Task<bool> UpdatePayrollAsync(Payroll payroll)
        {
            try
            {
                Console.WriteLine($"[PAYROLL_SERVICE] Updating payroll ID: {payroll.Id}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var existing = await context.Payrolls.FindAsync(payroll.Id);

                    if (existing == null)
                    {
                        Console.WriteLine($"[PAYROLL_SERVICE] Payroll not found: {payroll.Id}");
                        return false;
                    }

                    existing.BasicSalary = payroll.BasicSalary;
                    existing.Allowances = payroll.Allowances;
                    existing.Deductions = payroll.Deductions;
                    existing.Tax = payroll.Tax;
                    existing.NetSalary = payroll.BasicSalary + payroll.Allowances - payroll.Deductions - payroll.Tax;
                    existing.Status = payroll.Status;
                    existing.Remarks = payroll.Remarks;
                    existing.UpdatedDate = DateTime.Now;

                    context.Payrolls.Update(existing);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[PAYROLL_SERVICE] Payroll updated successfully: {payroll.Id}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PAYROLL_SERVICE] Error updating payroll: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Delete a payroll record
        /// </summary>
        public async Task<bool> DeletePayrollAsync(int payrollId)
        {
            try
            {
                Console.WriteLine($"[PAYROLL_SERVICE] Deleting payroll ID: {payrollId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var payroll = await context.Payrolls.FindAsync(payrollId);

                    if (payroll == null)
                    {
                        Console.WriteLine($"[PAYROLL_SERVICE] Payroll not found: {payrollId}");
                        return false;
                    }

                    context.Payrolls.Remove(payroll);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[PAYROLL_SERVICE] Payroll deleted successfully: {payrollId}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PAYROLL_SERVICE] Error deleting payroll: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Get payroll by ID
        /// </summary>
        public async Task<Payroll?> GetPayrollByIdAsync(int payrollId)
        {
            try
            {
                Console.WriteLine($"[PAYROLL_SERVICE] Getting payroll ID: {payrollId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var payroll = await context.Payrolls.FindAsync(payrollId);

                    if (payroll == null)
                    {
                        Console.WriteLine($"[PAYROLL_SERVICE] Payroll not found: {payrollId}");
                    }

                    return payroll;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PAYROLL_SERVICE] Error getting payroll: {ex.Message}");
                return null;
            }
        }

    }
}

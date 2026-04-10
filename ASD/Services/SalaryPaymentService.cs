using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public class SalaryPaymentService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public SalaryPaymentService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        /// <summary>
        /// Get all pending salary payments for non-teaching staff
        /// </summary>
        public async Task<List<SalaryPayment>> GetPendingSalaryPaymentsAsync()
        {
            try
            {
                Console.WriteLine("[SALARY_PAYMENT_SERVICE] Getting pending salary payments...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var payments = await context.SalaryPayments
                        .Where(sp => sp.Status == "Pending" && sp.EmploymentType != "Teaching")
                        .OrderByDescending(sp => sp.PaymentDate)
                        .ToListAsync();

                    Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Found {payments.Count} pending salary payments for non-teaching staff");
                    return payments;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Error getting pending salary payments: {ex.Message}");
                return new List<SalaryPayment>();
            }
        }

        /// <summary>
        /// Get all salary payments with optional filtering (limited to recent records for performance)
        /// </summary>
        public async Task<List<SalaryPayment>> GetAllSalaryPaymentsAsync()
        {
            try
            {
                Console.WriteLine("[SALARY_PAYMENT_SERVICE] Getting all salary payments...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var payments = await context.SalaryPayments
                        .Where(sp => sp.EmploymentType != "Teaching")
                        .OrderByDescending(sp => sp.PaymentDate)
                        .Take(500)  // Limit to 500 most recent records for performance
                        .ToListAsync();

                    Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Found {payments.Count} salary payments for non-teaching staff");
                    return payments;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Error getting salary payments: {ex.Message}");
                return new List<SalaryPayment>();
            }
        }

        /// <summary>
        /// Get salary payments by status
        /// </summary>
        public async Task<List<SalaryPayment>> GetSalaryPaymentsByStatusAsync(string status)
        {
            try
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Getting salary payments with status: {status}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var payments = await context.SalaryPayments
                        .Where(sp => sp.Status == status && sp.EmploymentType != "Teaching")
                        .OrderByDescending(sp => sp.PaymentDate)
                        .ToListAsync();

                    Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Found {payments.Count} salary payments for non-teaching staff");
                    return payments;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Error getting salary payments: {ex.Message}");
                return new List<SalaryPayment>();
            }
        }

        /// <summary>
        /// Get salary payment by ID
        /// </summary>
        public async Task<SalaryPayment?> GetSalaryPaymentByIdAsync(int paymentId)
        {
            try
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Getting salary payment ID: {paymentId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var payment = await context.SalaryPayments.FindAsync(paymentId);
                    return payment;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Error getting salary payment: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Create a new salary payment
        /// </summary>
        public async Task<SalaryPayment?> CreateSalaryPaymentAsync(SalaryPayment payment)
        {
            try
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Creating salary payment for: {payment.EmployeeName}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    payment.CreatedDate = DateTime.Now;
                    context.SalaryPayments.Add(payment);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Salary payment created successfully with ID: {payment.Id}");
                    return payment;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Error creating salary payment: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Update a salary payment
        /// </summary>
        public async Task<bool> UpdateSalaryPaymentAsync(SalaryPayment payment)
        {
            try
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Updating salary payment ID: {payment.Id}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var existing = await context.SalaryPayments.FindAsync(payment.Id);

                    if (existing == null)
                    {
                        Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Salary payment not found: {payment.Id}");
                        return false;
                    }

                    existing.AmountPaid = payment.AmountPaid;
                    existing.PaymentMethod = payment.PaymentMethod;
                    existing.Status = payment.Status;
                    existing.ReferenceNumber = payment.ReferenceNumber;
                    existing.Remarks = payment.Remarks;
                    existing.UpdatedDate = DateTime.Now;

                    await context.SaveChangesAsync();

                    Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Salary payment updated successfully");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Error updating salary payment: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Process a salary payment (mark as completed)
        /// </summary>
        public async Task<bool> ProcessSalaryPaymentAsync(int paymentId, int cashierId, string cashierName, string paymentMethod)
        {
            try
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Processing salary payment ID: {paymentId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var payment = await context.SalaryPayments.FindAsync(paymentId);

                    if (payment == null)
                    {
                        Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Salary payment not found: {paymentId}");
                        return false;
                    }

                    payment.Status = "Completed";
                    payment.CashierId = cashierId;
                    payment.CashierName = cashierName;
                    payment.PaymentMethod = paymentMethod;
                    payment.PaymentDate = DateTime.Now;
                    payment.AmountPaid = payment.NetSalary;
                    payment.UpdatedDate = DateTime.Now;

                    await context.SaveChangesAsync();

                    Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Salary payment processed successfully");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Error processing salary payment: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Delete a salary payment
        /// </summary>
        public async Task<bool> DeleteSalaryPaymentAsync(int paymentId)
        {
            try
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Deleting salary payment ID: {paymentId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var payment = await context.SalaryPayments.FindAsync(paymentId);

                    if (payment == null)
                    {
                        Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Salary payment not found: {paymentId}");
                        return false;
                    }

                    context.SalaryPayments.Remove(payment);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Salary payment deleted successfully");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Error deleting salary payment: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Get pending payroll for non-teaching staff
        /// </summary>
        public async Task<List<Payroll>> GetPendingPayrollForNonTeachingAsync()
        {
            try
            {
                Console.WriteLine("[SALARY_PAYMENT_SERVICE] Getting pending payroll for non-teaching staff...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    // Get approved payroll records
                    var payrolls = await context.Payrolls
                        .Where(p => p.Status == "Approved")
                        .OrderByDescending(p => p.PayrollPeriod)
                        .ToListAsync();

                    Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Found {payrolls.Count} pending payroll records");
                    return payrolls;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SALARY_PAYMENT_SERVICE] Error getting pending payroll: {ex.Message}");
                return new List<Payroll>();
            }
        }
    }
}

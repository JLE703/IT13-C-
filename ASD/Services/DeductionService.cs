using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public class DeductionService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public DeductionService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        /// <summary>
        /// Get all deductions
        /// </summary>
        public async Task<List<Deduction>> GetAllDeductionsAsync()
        {
            try
            {
                Console.WriteLine("[DEDUCTION_SERVICE] Fetching all deductions");
                using (var context = _contextFactory.CreateDbContext())
                {
                    var deductions = await context.Deductions.ToListAsync();
                    Console.WriteLine($"[DEDUCTION_SERVICE] Found {deductions.Count} deductions");
                    return deductions;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEDUCTION_SERVICE] Error fetching deductions: {ex.Message}");
                return new List<Deduction>();
            }
        }

        /// <summary>
        /// Get deductions by employee ID
        /// </summary>
        public async Task<List<Deduction>> GetDeductionsByEmployeeAsync(string employeeId)
        {
            try
            {
                Console.WriteLine($"[DEDUCTION_SERVICE] Fetching deductions for employee: {employeeId}");
                using (var context = _contextFactory.CreateDbContext())
                {
                    var deductions = await context.Deductions
                        .Where(d => d.EmployeeId == employeeId)
                        .ToListAsync();
                    Console.WriteLine($"[DEDUCTION_SERVICE] Found {deductions.Count} deductions for {employeeId}");
                    return deductions;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEDUCTION_SERVICE] Error fetching deductions: {ex.Message}");
                return new List<Deduction>();
            }
        }

        /// <summary>
        /// Get deductions by period
        /// </summary>
        public async Task<List<Deduction>> GetDeductionsByPeriodAsync(string deductionPeriod)
        {
            try
            {
                Console.WriteLine($"[DEDUCTION_SERVICE] Fetching deductions for period: {deductionPeriod}");
                using (var context = _contextFactory.CreateDbContext())
                {
                    var deductions = await context.Deductions
                        .Where(d => d.DeductionPeriod == deductionPeriod)
                        .ToListAsync();
                    Console.WriteLine($"[DEDUCTION_SERVICE] Found {deductions.Count} deductions for period {deductionPeriod}");
                    return deductions;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEDUCTION_SERVICE] Error fetching deductions: {ex.Message}");
                return new List<Deduction>();
            }
        }

        /// <summary>
        /// Get deduction by ID
        /// </summary>
        public async Task<Deduction?> GetDeductionByIdAsync(int deductionId)
        {
            try
            {
                Console.WriteLine($"[DEDUCTION_SERVICE] Fetching deduction ID: {deductionId}");
                using (var context = _contextFactory.CreateDbContext())
                {
                    var deduction = await context.Deductions.FindAsync(deductionId);
                    if (deduction != null)
                    {
                        Console.WriteLine($"[DEDUCTION_SERVICE] Found deduction: {deduction.DeductionType}");
                    }
                    return deduction;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEDUCTION_SERVICE] Error fetching deduction: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Create a new deduction
        /// </summary>
        public async Task<Deduction?> CreateDeductionAsync(Deduction deduction)
        {
            try
            {
                Console.WriteLine($"[DEDUCTION_SERVICE] Creating deduction for employee: {deduction.EmployeeId}, Type: {deduction.DeductionType}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    deduction.CreatedDate = DateTime.Now;
                    context.Deductions.Add(deduction);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[DEDUCTION_SERVICE] Deduction created successfully with ID: {deduction.Id}");
                    return deduction;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEDUCTION_SERVICE] Error creating deduction: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Update a deduction
        /// </summary>
        public async Task<bool> UpdateDeductionAsync(Deduction deduction)
        {
            try
            {
                Console.WriteLine($"[DEDUCTION_SERVICE] Updating deduction ID: {deduction.Id}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var existing = await context.Deductions.FindAsync(deduction.Id);

                    if (existing == null)
                    {
                        Console.WriteLine($"[DEDUCTION_SERVICE] Deduction not found: {deduction.Id}");
                        return false;
                    }

                    existing.DeductionType = deduction.DeductionType;
                    existing.Amount = deduction.Amount;
                    existing.DeductionPeriod = deduction.DeductionPeriod;
                    existing.Description = deduction.Description;
                    existing.Status = deduction.Status;
                    existing.UpdatedDate = DateTime.Now;

                    context.Deductions.Update(existing);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[DEDUCTION_SERVICE] Deduction updated successfully: {deduction.Id}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEDUCTION_SERVICE] Error updating deduction: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Delete a deduction
        /// </summary>
        public async Task<bool> DeleteDeductionAsync(int deductionId)
        {
            try
            {
                Console.WriteLine($"[DEDUCTION_SERVICE] Deleting deduction ID: {deductionId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var deduction = await context.Deductions.FindAsync(deductionId);

                    if (deduction == null)
                    {
                        Console.WriteLine($"[DEDUCTION_SERVICE] Deduction not found: {deductionId}");
                        return false;
                    }

                    context.Deductions.Remove(deduction);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[DEDUCTION_SERVICE] Deduction deleted successfully: {deductionId}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEDUCTION_SERVICE] Error deleting deduction: {ex.Message}");
                return false;
            }
        }
    }
}

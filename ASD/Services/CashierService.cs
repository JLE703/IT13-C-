using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public class CashierService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public CashierService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        /// <summary>
        /// Get all cashiers
        /// </summary>
        public async Task<List<Cashier>> GetAllCashiersAsync()
        {
            try
            {
                Console.WriteLine("[CASHIER_SERVICE] Getting all cashiers...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var cashiers = await context.Cashiers
                        .OrderBy(c => c.FirstName)
                        .ToListAsync();

                    Console.WriteLine($"[CASHIER_SERVICE] Found {cashiers.Count} cashiers");
                    return cashiers;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_SERVICE] Error getting cashiers: {ex.Message}");
                return new List<Cashier>();
            }
        }

        /// <summary>
        /// Get active cashiers only
        /// </summary>
        public async Task<List<Cashier>> GetActiveCashiersAsync()
        {
            try
            {
                Console.WriteLine("[CASHIER_SERVICE] Getting active cashiers...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var cashiers = await context.Cashiers
                        .Where(c => c.IsActive && c.Status == "Active")
                        .OrderBy(c => c.FirstName)
                        .ToListAsync();

                    Console.WriteLine($"[CASHIER_SERVICE] Found {cashiers.Count} active cashiers");
                    return cashiers;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_SERVICE] Error getting active cashiers: {ex.Message}");
                return new List<Cashier>();
            }
        }

        /// <summary>
        /// Get cashier by ID
        /// </summary>
        public async Task<Cashier?> GetCashierByIdAsync(int cashierId)
        {
            try
            {
                Console.WriteLine($"[CASHIER_SERVICE] Getting cashier ID: {cashierId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var cashier = await context.Cashiers.FindAsync(cashierId);
                    return cashier;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_SERVICE] Error getting cashier: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Create a new cashier
        /// </summary>
        public async Task<Cashier?> CreateCashierAsync(Cashier cashier)
        {
            try
            {
                Console.WriteLine($"[CASHIER_SERVICE] Creating cashier: {cashier.FirstName} {cashier.LastName}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    // Check if cashier already exists
                    var existing = await context.Cashiers
                        .FirstOrDefaultAsync(c => c.Email == cashier.Email);

                    if (existing != null)
                    {
                        Console.WriteLine($"[CASHIER_SERVICE] Cashier already exists with email: {cashier.Email}");
                        return null;
                    }

                    cashier.CreatedDate = DateTime.Now;
                    context.Cashiers.Add(cashier);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[CASHIER_SERVICE] Cashier created successfully with ID: {cashier.Id}");
                    return cashier;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_SERVICE] Error creating cashier: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Update a cashier
        /// </summary>
        public async Task<bool> UpdateCashierAsync(Cashier cashier)
        {
            try
            {
                Console.WriteLine($"[CASHIER_SERVICE] Updating cashier ID: {cashier.Id}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var existing = await context.Cashiers.FindAsync(cashier.Id);

                    if (existing == null)
                    {
                        Console.WriteLine($"[CASHIER_SERVICE] Cashier not found: {cashier.Id}");
                        return false;
                    }

                    existing.FirstName = cashier.FirstName;
                    existing.LastName = cashier.LastName;
                    existing.Email = cashier.Email;
                    existing.PhoneNumber = cashier.PhoneNumber;
                    existing.Department = cashier.Department;
                    existing.Position = cashier.Position;
                    existing.FloatAmount = cashier.FloatAmount;
                    existing.Status = cashier.Status;
                    existing.Remarks = cashier.Remarks;
                    existing.IsActive = cashier.IsActive;
                    existing.UpdatedDate = DateTime.Now;

                    context.Cashiers.Update(existing);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[CASHIER_SERVICE] Cashier updated successfully: {cashier.Id}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_SERVICE] Error updating cashier: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Delete a cashier
        /// </summary>
        public async Task<bool> DeleteCashierAsync(int cashierId)
        {
            try
            {
                Console.WriteLine($"[CASHIER_SERVICE] Deleting cashier ID: {cashierId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var cashier = await context.Cashiers.FindAsync(cashierId);

                    if (cashier == null)
                    {
                        Console.WriteLine($"[CASHIER_SERVICE] Cashier not found: {cashierId}");
                        return false;
                    }

                    context.Cashiers.Remove(cashier);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[CASHIER_SERVICE] Cashier deleted successfully: {cashierId}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_SERVICE] Error deleting cashier: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Get cashiers by department
        /// </summary>
        public async Task<List<Cashier>> GetCashiersByDepartmentAsync(string department)
        {
            try
            {
                Console.WriteLine($"[CASHIER_SERVICE] Getting cashiers for department: {department}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var cashiers = await context.Cashiers
                        .Where(c => c.Department == department)
                        .OrderBy(c => c.FirstName)
                        .ToListAsync();

                    Console.WriteLine($"[CASHIER_SERVICE] Found {cashiers.Count} cashiers in {department}");
                    return cashiers;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_SERVICE] Error getting cashiers by department: {ex.Message}");
                return new List<Cashier>();
            }
        }
    }
}

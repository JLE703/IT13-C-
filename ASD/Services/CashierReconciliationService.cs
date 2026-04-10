using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public class CashierReconciliationService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        private readonly CashierTransactionService _transactionService;

        public CashierReconciliationService(IDbContextFactory<ApplicationDbContext> contextFactory, CashierTransactionService transactionService)
        {
            _contextFactory = contextFactory;
            _transactionService = transactionService;
        }

        /// <summary>
        /// Get all reconciliations
        /// </summary>
        public async Task<List<CashierReconciliation>> GetAllReconciliationsAsync()
        {
            try
            {
                Console.WriteLine("[CASHIER_RECONCILIATION_SERVICE] Getting all reconciliations...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var reconciliations = await context.CashierReconciliations
                        .OrderByDescending(r => r.ReconciliationDate)
                        .ToListAsync();

                    Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Found {reconciliations.Count} reconciliations");
                    return reconciliations;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Error getting reconciliations: {ex.Message}");
                return new List<CashierReconciliation>();
            }
        }

        /// <summary>
        /// Get reconciliations by cashier
        /// </summary>
        public async Task<List<CashierReconciliation>> GetReconciliationsByCashierAsync(int cashierId)
        {
            try
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Getting reconciliations for cashier: {cashierId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var reconciliations = await context.CashierReconciliations
                        .Where(r => r.CashierId == cashierId)
                        .OrderByDescending(r => r.ReconciliationDate)
                        .ToListAsync();

                    Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Found {reconciliations.Count} reconciliations for cashier {cashierId}");
                    return reconciliations;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Error getting reconciliations: {ex.Message}");
                return new List<CashierReconciliation>();
            }
        }

        /// <summary>
        /// Get reconciliation by ID
        /// </summary>
        public async Task<CashierReconciliation?> GetReconciliationByIdAsync(int reconciliationId)
        {
            try
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Getting reconciliation ID: {reconciliationId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var reconciliation = await context.CashierReconciliations.FindAsync(reconciliationId);
                    return reconciliation;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Error getting reconciliation: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Create a new reconciliation
        /// </summary>
        public async Task<CashierReconciliation?> CreateReconciliationAsync(CashierReconciliation reconciliation)
        {
            try
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Creating reconciliation for cashier: {reconciliation.CashierId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    // Calculate variance
                    reconciliation.Variance = reconciliation.ActualBalance - reconciliation.ExpectedBalance;
                    
                    // Determine status
                    if (reconciliation.Variance == 0)
                    {
                        reconciliation.Status = "Balanced";
                    }
                    else
                    {
                        reconciliation.Status = "Discrepancy";
                    }

                    reconciliation.CreatedDate = DateTime.Now;
                    context.CashierReconciliations.Add(reconciliation);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Reconciliation created successfully with ID: {reconciliation.Id}");
                    return reconciliation;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Error creating reconciliation: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Update a reconciliation
        /// </summary>
        public async Task<bool> UpdateReconciliationAsync(CashierReconciliation reconciliation)
        {
            try
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Updating reconciliation ID: {reconciliation.Id}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var existing = await context.CashierReconciliations.FindAsync(reconciliation.Id);

                    if (existing == null)
                    {
                        Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Reconciliation not found: {reconciliation.Id}");
                        return false;
                    }

                    existing.ActualBalance = reconciliation.ActualBalance;
                    existing.Variance = reconciliation.ActualBalance - existing.ExpectedBalance;
                    existing.Status = existing.Variance == 0 ? "Balanced" : "Discrepancy";
                    existing.Notes = reconciliation.Notes;
                    existing.UpdatedDate = DateTime.Now;

                    context.CashierReconciliations.Update(existing);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Reconciliation updated successfully: {reconciliation.Id}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Error updating reconciliation: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Delete a reconciliation
        /// </summary>
        public async Task<bool> DeleteReconciliationAsync(int reconciliationId)
        {
            try
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Deleting reconciliation ID: {reconciliationId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var reconciliation = await context.CashierReconciliations.FindAsync(reconciliationId);

                    if (reconciliation == null)
                    {
                        Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Reconciliation not found: {reconciliationId}");
                        return false;
                    }

                    context.CashierReconciliations.Remove(reconciliation);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Reconciliation deleted successfully: {reconciliationId}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Error deleting reconciliation: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Get latest reconciliation for a cashier
        /// </summary>
        public async Task<CashierReconciliation?> GetLatestReconciliationAsync(int cashierId)
        {
            try
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Getting latest reconciliation for cashier: {cashierId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var reconciliation = await context.CashierReconciliations
                        .Where(r => r.CashierId == cashierId)
                        .OrderByDescending(r => r.ReconciliationDate)
                        .FirstOrDefaultAsync();

                    return reconciliation;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Error getting latest reconciliation: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Get reconciliation summary statistics
        /// </summary>
        public async Task<(int TotalReconciliations, int BalancedCount, int DiscrepancyCount)> GetReconciliationStatsAsync()
        {
            try
            {
                Console.WriteLine("[CASHIER_RECONCILIATION_SERVICE] Getting reconciliation statistics...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var reconciliations = await context.CashierReconciliations.ToListAsync();
                    
                    int total = reconciliations.Count;
                    int balanced = reconciliations.Count(r => r.Status == "Balanced");
                    int discrepancy = reconciliations.Count(r => r.Status == "Discrepancy");

                    Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Stats - Total: {total}, Balanced: {balanced}, Discrepancy: {discrepancy}");
                    return (total, balanced, discrepancy);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_RECONCILIATION_SERVICE] Error getting statistics: {ex.Message}");
                return (0, 0, 0);
            }
        }
    }
}

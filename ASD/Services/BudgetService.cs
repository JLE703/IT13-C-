using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public class BudgetService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public BudgetService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        /// <summary>
        /// Get all budgets
        /// </summary>
        public async Task<List<Budget>> GetAllBudgetsAsync()
        {
            try
            {
                Console.WriteLine("[BUDGET_SERVICE] Getting all budgets...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var budgets = await context.Budgets
                        .OrderBy(b => b.DepartmentName)
                        .ToListAsync();

                    Console.WriteLine($"[BUDGET_SERVICE] Found {budgets.Count} budgets");
                    return budgets;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BUDGET_SERVICE] Error getting budgets: {ex.Message}");
                return new List<Budget>();
            }
        }

        /// <summary>
        /// Get budgets for a specific fiscal year
        /// </summary>
        public async Task<List<Budget>> GetBudgetsByYearAsync(string fiscalYear)
        {
            try
            {
                Console.WriteLine($"[BUDGET_SERVICE] Getting budgets for year: {fiscalYear}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var budgets = await context.Budgets
                        .Where(b => b.FiscalYear == fiscalYear)
                        .OrderBy(b => b.DepartmentName)
                        .ToListAsync();

                    Console.WriteLine($"[BUDGET_SERVICE] Found {budgets.Count} budgets for {fiscalYear}");
                    return budgets;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BUDGET_SERVICE] Error getting budgets by year: {ex.Message}");
                return new List<Budget>();
            }
        }

        /// <summary>
        /// Get budget for a specific department
        /// </summary>
        public async Task<Budget?> GetBudgetByDepartmentAsync(string departmentName)
        {
            try
            {
                Console.WriteLine($"[BUDGET_SERVICE] Getting budget for department: {departmentName}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var budget = await context.Budgets
                        .FirstOrDefaultAsync(b => b.DepartmentName == departmentName);

                    if (budget == null)
                    {
                        Console.WriteLine($"[BUDGET_SERVICE] Budget not found for: {departmentName}");
                    }

                    return budget;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BUDGET_SERVICE] Error getting budget: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Create a new budget
        /// </summary>
        public async Task<Budget?> CreateBudgetAsync(Budget budget)
        {
            try
            {
                Console.WriteLine($"[BUDGET_SERVICE] Creating budget for: {budget.DepartmentName}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    // Check if budget already exists for this department and year
                    var existing = await context.Budgets
                        .FirstOrDefaultAsync(b => b.DepartmentName == budget.DepartmentName && b.FiscalYear == budget.FiscalYear);

                    if (existing != null)
                    {
                        Console.WriteLine($"[BUDGET_SERVICE] Budget already exists for {budget.DepartmentName} in {budget.FiscalYear}");
                        return null;
                    }

                    budget.CreatedDate = DateTime.Now;
                    context.Budgets.Add(budget);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[BUDGET_SERVICE] Budget created successfully with ID: {budget.Id}");
                    return budget;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BUDGET_SERVICE] Error creating budget: {ex.Message}");
                Console.WriteLine($"[BUDGET_SERVICE] Stack trace: {ex.StackTrace}");
                return null;
            }
        }

        /// <summary>
        /// Update a budget
        /// </summary>
        public async Task<bool> UpdateBudgetAsync(Budget budget)
        {
            try
            {
                Console.WriteLine($"[BUDGET_SERVICE] Updating budget ID: {budget.Id}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var existing = await context.Budgets.FindAsync(budget.Id);

                    if (existing == null)
                    {
                        Console.WriteLine($"[BUDGET_SERVICE] Budget not found: {budget.Id}");
                        return false;
                    }

                    existing.AllocatedAmount = budget.AllocatedAmount;
                    existing.SpentAmount = budget.SpentAmount;
                    existing.Status = budget.Status;
                    existing.Notes = budget.Notes;
                    existing.UpdatedDate = DateTime.Now;

                    context.Budgets.Update(existing);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[BUDGET_SERVICE] Budget updated successfully: {budget.Id}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BUDGET_SERVICE] Error updating budget: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Delete a budget
        /// </summary>
        public async Task<bool> DeleteBudgetAsync(int budgetId)
        {
            try
            {
                Console.WriteLine($"[BUDGET_SERVICE] Deleting budget ID: {budgetId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var budget = await context.Budgets.FindAsync(budgetId);

                    if (budget == null)
                    {
                        Console.WriteLine($"[BUDGET_SERVICE] Budget not found: {budgetId}");
                        return false;
                    }

                    context.Budgets.Remove(budget);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[BUDGET_SERVICE] Budget deleted successfully: {budgetId}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BUDGET_SERVICE] Error deleting budget: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Get budget summary statistics
        /// </summary>
        public async Task<(decimal TotalAllocated, decimal TotalSpent, decimal TotalRemaining)> GetBudgetSummaryAsync()
        {
            try
            {
                Console.WriteLine("[BUDGET_SERVICE] Getting budget summary...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var budgets = await context.Budgets.ToListAsync();
                    
                    decimal totalAllocated = budgets.Sum(b => b.AllocatedAmount);
                    decimal totalSpent = budgets.Sum(b => b.SpentAmount);
                    decimal totalRemaining = totalAllocated - totalSpent;

                    Console.WriteLine($"[BUDGET_SERVICE] Summary - Allocated: {totalAllocated}, Spent: {totalSpent}, Remaining: {totalRemaining}");
                    return (totalAllocated, totalSpent, totalRemaining);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BUDGET_SERVICE] Error getting summary: {ex.Message}");
                return (0, 0, 0);
            }
        }
    }
}

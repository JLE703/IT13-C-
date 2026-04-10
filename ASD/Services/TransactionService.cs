using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public class TransactionService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public TransactionService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        /// <summary>
        /// Get all transactions
        /// </summary>
        public async Task<List<Transaction>> GetAllTransactionsAsync()
        {
            try
            {
                Console.WriteLine("[TRANSACTION_SERVICE] Getting all transactions...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var transactions = await context.Transactions
                        .OrderByDescending(t => t.TransactionDate)
                        .ToListAsync();

                    Console.WriteLine($"[TRANSACTION_SERVICE] Found {transactions.Count} transactions");
                    return transactions;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TRANSACTION_SERVICE] Error getting transactions: {ex.Message}");
                return new List<Transaction>();
            }
        }

        /// <summary>
        /// Get transactions by type
        /// </summary>
        public async Task<List<Transaction>> GetTransactionsByTypeAsync(string type)
        {
            try
            {
                Console.WriteLine($"[TRANSACTION_SERVICE] Getting transactions by type: {type}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var transactions = await context.Transactions
                        .Where(t => t.TransactionType == type)
                        .OrderByDescending(t => t.TransactionDate)
                        .ToListAsync();

                    Console.WriteLine($"[TRANSACTION_SERVICE] Found {transactions.Count} {type} transactions");
                    return transactions;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TRANSACTION_SERVICE] Error getting transactions by type: {ex.Message}");
                return new List<Transaction>();
            }
        }

        /// <summary>
        /// Get transactions by date range
        /// </summary>
        public async Task<List<Transaction>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                Console.WriteLine($"[TRANSACTION_SERVICE] Getting transactions from {startDate:d} to {endDate:d}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var transactions = await context.Transactions
                        .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate)
                        .OrderByDescending(t => t.TransactionDate)
                        .ToListAsync();

                    Console.WriteLine($"[TRANSACTION_SERVICE] Found {transactions.Count} transactions in date range");
                    return transactions;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TRANSACTION_SERVICE] Error getting transactions by date: {ex.Message}");
                return new List<Transaction>();
            }
        }

        /// <summary>
        /// Create a new transaction
        /// </summary>
        public async Task<Transaction?> CreateTransactionAsync(Transaction transaction)
        {
            try
            {
                Console.WriteLine($"[TRANSACTION_SERVICE] Creating transaction: {transaction.ReferenceNumber}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    transaction.CreatedDate = DateTime.Now;
                    context.Transactions.Add(transaction);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[TRANSACTION_SERVICE] Transaction created successfully with ID: {transaction.Id}");
                    return transaction;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TRANSACTION_SERVICE] Error creating transaction: {ex.Message}");
                Console.WriteLine($"[TRANSACTION_SERVICE] Stack trace: {ex.StackTrace}");
                return null;
            }
        }

        /// <summary>
        /// Update a transaction
        /// </summary>
        public async Task<bool> UpdateTransactionAsync(Transaction transaction)
        {
            try
            {
                Console.WriteLine($"[TRANSACTION_SERVICE] Updating transaction ID: {transaction.Id}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var existing = await context.Transactions.FindAsync(transaction.Id);

                    if (existing == null)
                    {
                        Console.WriteLine($"[TRANSACTION_SERVICE] Transaction not found: {transaction.Id}");
                        return false;
                    }

                    existing.TransactionDate = transaction.TransactionDate;
                    existing.TransactionType = transaction.TransactionType;
                    existing.Category = transaction.Category;
                    existing.Amount = transaction.Amount;
                    existing.FromAccount = transaction.FromAccount;
                    existing.ToAccount = transaction.ToAccount;
                    existing.Status = transaction.Status;
                    existing.Description = transaction.Description;
                    existing.UpdatedDate = DateTime.Now;

                    context.Transactions.Update(existing);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[TRANSACTION_SERVICE] Transaction updated successfully: {transaction.Id}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TRANSACTION_SERVICE] Error updating transaction: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Delete a transaction
        /// </summary>
        public async Task<bool> DeleteTransactionAsync(int transactionId)
        {
            try
            {
                Console.WriteLine($"[TRANSACTION_SERVICE] Deleting transaction ID: {transactionId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var transaction = await context.Transactions.FindAsync(transactionId);

                    if (transaction == null)
                    {
                        Console.WriteLine($"[TRANSACTION_SERVICE] Transaction not found: {transactionId}");
                        return false;
                    }

                    context.Transactions.Remove(transaction);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[TRANSACTION_SERVICE] Transaction deleted successfully: {transactionId}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TRANSACTION_SERVICE] Error deleting transaction: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Get transaction summary statistics
        /// </summary>
        public async Task<(decimal TotalIncome, decimal TotalExpense, decimal NetBalance)> GetTransactionSummaryAsync()
        {
            try
            {
                Console.WriteLine("[TRANSACTION_SERVICE] Getting transaction summary...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var transactions = await context.Transactions
                        .Where(t => t.Status == "Completed")
                        .ToListAsync();
                    
                    decimal totalIncome = transactions
                        .Where(t => t.TransactionType == "Income")
                        .Sum(t => t.Amount);
                    
                    decimal totalExpense = transactions
                        .Where(t => t.TransactionType == "Expense")
                        .Sum(t => t.Amount);
                    
                    decimal netBalance = totalIncome - totalExpense;

                    Console.WriteLine($"[TRANSACTION_SERVICE] Summary - Income: {totalIncome}, Expense: {totalExpense}, Net: {netBalance}");
                    return (totalIncome, totalExpense, netBalance);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TRANSACTION_SERVICE] Error getting summary: {ex.Message}");
                return (0, 0, 0);
            }
        }
    }
}

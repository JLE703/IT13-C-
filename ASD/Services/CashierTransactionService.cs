using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public class CashierTransactionService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public CashierTransactionService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        /// <summary>
        /// Get all cashier transactions
        /// </summary>
        public async Task<List<CashierTransaction>> GetAllTransactionsAsync()
        {
            try
            {
                Console.WriteLine("[CASHIER_TRANSACTION_SERVICE] Getting all transactions...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var transactions = await context.CashierTransactions
                        .OrderByDescending(t => t.TransactionDate)
                        .ToListAsync();

                    Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Found {transactions.Count} transactions");
                    return transactions;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Error getting transactions: {ex.Message}");
                return new List<CashierTransaction>();
            }
        }

        /// <summary>
        /// Get transactions by cashier ID
        /// </summary>
        public async Task<List<CashierTransaction>> GetTransactionsByCashierAsync(int cashierId)
        {
            try
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Getting transactions for cashier: {cashierId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var transactions = await context.CashierTransactions
                        .Where(t => t.CashierId == cashierId)
                        .OrderByDescending(t => t.TransactionDate)
                        .ToListAsync();

                    Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Found {transactions.Count} transactions for cashier {cashierId}");
                    return transactions;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Error getting transactions: {ex.Message}");
                return new List<CashierTransaction>();
            }
        }

        /// <summary>
        /// Get transactions by date range
        /// </summary>
        public async Task<List<CashierTransaction>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Getting transactions from {startDate:d} to {endDate:d}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var transactions = await context.CashierTransactions
                        .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate)
                        .OrderByDescending(t => t.TransactionDate)
                        .ToListAsync();

                    Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Found {transactions.Count} transactions in date range");
                    return transactions;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Error getting transactions by date: {ex.Message}");
                return new List<CashierTransaction>();
            }
        }

        /// <summary>
        /// Get transactions by type
        /// </summary>
        public async Task<List<CashierTransaction>> GetTransactionsByTypeAsync(string transactionType)
        {
            try
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Getting {transactionType} transactions...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var transactions = await context.CashierTransactions
                        .Where(t => t.TransactionType == transactionType)
                        .OrderByDescending(t => t.TransactionDate)
                        .ToListAsync();

                    Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Found {transactions.Count} {transactionType} transactions");
                    return transactions;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Error getting transactions by type: {ex.Message}");
                return new List<CashierTransaction>();
            }
        }

        /// <summary>
        /// Create a new transaction
        /// </summary>
        public async Task<CashierTransaction?> CreateTransactionAsync(CashierTransaction transaction)
        {
            try
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Creating transaction: {transaction.TransactionType} - ₱{transaction.Amount}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    transaction.CreatedDate = DateTime.Now;
                    context.CashierTransactions.Add(transaction);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Transaction created successfully with ID: {transaction.Id}");
                    return transaction;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Error creating transaction: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Update a transaction
        /// </summary>
        public async Task<bool> UpdateTransactionAsync(CashierTransaction transaction)
        {
            try
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Updating transaction ID: {transaction.Id}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var existing = await context.CashierTransactions.FindAsync(transaction.Id);

                    if (existing == null)
                    {
                        Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Transaction not found: {transaction.Id}");
                        return false;
                    }

                    existing.TransactionDate = transaction.TransactionDate;
                    existing.TransactionType = transaction.TransactionType;
                    existing.Category = transaction.Category;
                    existing.Amount = transaction.Amount;
                    existing.ReferenceNumber = transaction.ReferenceNumber;
                    existing.PaymentMethod = transaction.PaymentMethod;
                    existing.Description = transaction.Description;
                    existing.Status = transaction.Status;
                    existing.ReceiptNumber = transaction.ReceiptNumber;
                    existing.UpdatedDate = DateTime.Now;

                    context.CashierTransactions.Update(existing);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Transaction updated successfully: {transaction.Id}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Error updating transaction: {ex.Message}");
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
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Deleting transaction ID: {transactionId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var transaction = await context.CashierTransactions.FindAsync(transactionId);

                    if (transaction == null)
                    {
                        Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Transaction not found: {transactionId}");
                        return false;
                    }

                    context.CashierTransactions.Remove(transaction);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Transaction deleted successfully: {transactionId}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Error deleting transaction: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Get daily summary for a cashier
        /// </summary>
        public async Task<(decimal TotalCashIn, decimal TotalCashOut, decimal NetAmount)> GetDailySummaryAsync(int cashierId, DateTime date)
        {
            try
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Getting daily summary for cashier {cashierId} on {date:d}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var transactions = await context.CashierTransactions
                        .Where(t => t.CashierId == cashierId && t.TransactionDate.Date == date.Date && t.Status == "Completed")
                        .ToListAsync();

                    decimal totalCashIn = transactions
                        .Where(t => t.TransactionType == "Cash In" || t.TransactionType == "Sale")
                        .Sum(t => t.Amount);

                    decimal totalCashOut = transactions
                        .Where(t => t.TransactionType == "Cash Out" || t.TransactionType == "Refund")
                        .Sum(t => t.Amount);

                    decimal netAmount = totalCashIn - totalCashOut;

                    Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Daily Summary - In: ₱{totalCashIn}, Out: ₱{totalCashOut}, Net: ₱{netAmount}");
                    return (totalCashIn, totalCashOut, netAmount);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Error getting daily summary: {ex.Message}");
                return (0, 0, 0);
            }
        }

        /// <summary>
        /// Get transactions for today
        /// </summary>
        public async Task<List<CashierTransaction>> GetTodayTransactionsAsync(int cashierId)
        {
            try
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Getting today's transactions for cashier: {cashierId}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var today = DateTime.Now.Date;
                    var transactions = await context.CashierTransactions
                        .Where(t => t.CashierId == cashierId && t.TransactionDate.Date == today)
                        .OrderByDescending(t => t.TransactionDate)
                        .ToListAsync();

                    Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Found {transactions.Count} transactions for today");
                    return transactions;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CASHIER_TRANSACTION_SERVICE] Error getting today's transactions: {ex.Message}");
                return new List<CashierTransaction>();
            }
        }
    }
}

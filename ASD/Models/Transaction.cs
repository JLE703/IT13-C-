namespace ASD.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; } = null!; // Income, Expense, Transfer
        public string Category { get; set; } = null!;
        public decimal Amount { get; set; }
        public string FromAccount { get; set; } = null!;
        public string ToAccount { get; set; } = null!;
        public string ReferenceNumber { get; set; } = null!;
        public string Status { get; set; } = "Pending"; // Pending, Approved, Completed, Cancelled
        public string? Description { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
    }
}

namespace ASD.Models
{
    public class CashierTransaction
    {
        public int Id { get; set; }
        public int CashierId { get; set; }
        public string CashierName { get; set; } = null!;
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; } = null!; // Cash In, Cash Out, Sale, Refund, Adjustment
        public string Category { get; set; } = null!; // Tuition, Fees, Supplies, etc.
        public decimal Amount { get; set; }
        public string ReferenceNumber { get; set; } = null!;
        public string PaymentMethod { get; set; } = "Cash"; // Cash, Check, Card, Online
        public string? Description { get; set; }
        public string Status { get; set; } = "Completed"; // Pending, Completed, Cancelled
        public string? ReceiptNumber { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
    }
}

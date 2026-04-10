namespace ASD.Models
{
    public class CashierReconciliation
    {
        public int Id { get; set; }
        public int CashierId { get; set; }
        public string CashierName { get; set; } = null!;
        public DateTime ReconciliationDate { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal TotalCashIn { get; set; }
        public decimal TotalCashOut { get; set; }
        public decimal ExpectedBalance { get; set; }
        public decimal ActualBalance { get; set; }
        public decimal Variance { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Balanced, Discrepancy
        public string? Notes { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
    }
}

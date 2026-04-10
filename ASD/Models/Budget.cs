namespace ASD.Models
{
    public class Budget
    {
        public int Id { get; set; }
        public string DepartmentName { get; set; } = null!;
        public decimal AllocatedAmount { get; set; }
        public decimal SpentAmount { get; set; }
        public string FiscalYear { get; set; } = null!; // Format: "2025"
        public string Status { get; set; } = "Active"; // Active, Frozen, Closed
        public string? Notes { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
    }
}

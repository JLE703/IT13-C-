namespace ASD.Models
{
    public class Deduction
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; } = null!;
        public string EmployeeName { get; set; } = null!;
        public string DeductionType { get; set; } = null!; // e.g., "Tax", "Insurance", "Loan", "Advance", "Other"
        public decimal Amount { get; set; }
        public string DeductionPeriod { get; set; } = null!; // Format: "yyyy-MM"
        public string Description { get; set; } = "";
        public string Status { get; set; } = "Active"; // Active, Inactive, Completed
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
    }
}

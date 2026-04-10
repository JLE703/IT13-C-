namespace ASD.Models
{
    public class Payroll
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; } = null!;
        public string EmployeeName { get; set; } = null!;
        public string PayrollPeriod { get; set; } = null!; // Format: "yyyy-MM"
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal Tax { get; set; }
        public decimal NetSalary { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Approved, Paid
        public string? Remarks { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
    }
}

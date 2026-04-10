namespace ASD.Models
{
    public class SalaryPayment
    {
        public int Id { get; set; }
        public int PayrollId { get; set; }
        public string EmployeeId { get; set; } = null!;
        public string EmployeeName { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string EmploymentType { get; set; } = null!;
        public string PayrollPeriod { get; set; } = null!;
        public decimal NetSalary { get; set; }
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; } = "Cash"; // Cash, Check, Bank Transfer
        public string Status { get; set; } = "Pending"; // Pending, Completed, Failed
        public DateTime PaymentDate { get; set; }
        public int CashierId { get; set; }
        public string? CashierName { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
    }
}

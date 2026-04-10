namespace ASD.Models
{
    public class Cashier
    {
        public int Id { get; set; }
        public string CashierId { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string Position { get; set; } = "Cashier";
        public decimal FloatAmount { get; set; } = 0; // Starting cash
        public string Status { get; set; } = "Active"; // Active, Inactive, On Leave
        public DateTime HireDate { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
    }
}

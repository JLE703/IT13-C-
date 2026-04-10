using Microsoft.EntityFrameworkCore;
using ASD.Models;

namespace ASD.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<LeaveBalance> LeaveBalances { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<Note> Notes { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<Budget> Budgets { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Deduction> Deductions { get; set; }
        public DbSet<Cashier> Cashiers { get; set; }
        public DbSet<CashierTransaction> CashierTransactions { get; set; }
        public DbSet<CashierReconciliation> CashierReconciliations { get; set; }
        public DbSet<SalaryPayment> SalaryPayments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Employee entity
            modelBuilder.Entity<Employee>()
                .HasKey(e => e.Id);

            // EmployeeId is a unique identifier but not the primary key
            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.EmployeeId)
                .IsUnique();

            // Configure AttendanceRecord entity
            modelBuilder.Entity<AttendanceRecord>()
                .HasKey(a => a.AttendanceId);
            
            modelBuilder.Entity<AttendanceRecord>()
                .ToTable("AttendanceRecords");
            
            // Configure property mappings
            modelBuilder.Entity<AttendanceRecord>()
                .Property(a => a.AttendanceId)
                .HasColumnName("AttendanceId");
            
            modelBuilder.Entity<AttendanceRecord>()
                .Property(a => a.EmployeeId)
                .HasColumnName("EmployeeId");
            
            modelBuilder.Entity<AttendanceRecord>()
                .Property(a => a.AttendanceDate)
                .HasColumnName("AttendanceDate");
            
            modelBuilder.Entity<AttendanceRecord>()
                .Property(a => a.CreatedDate)
                .HasColumnName("CreatedDate");

            // No foreign key - EmployeeId is just a string reference, allows recording attendance for any employee ID

            // Configure LeaveRequest entity
            modelBuilder.Entity<LeaveRequest>()
                .HasKey(lr => lr.LeaveRequestId);
            
            modelBuilder.Entity<LeaveRequest>()
                .ToTable("LeaveRequests");
            
            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.LeaveRequestId)
                .HasColumnName("LeaveRequestId");
            
            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.EmployeeId)
                .HasColumnName("EmployeeId");
            
            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.LeaveType)
                .HasColumnName("LeaveType");
            
            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.StartDate)
                .HasColumnName("StartDate");
            
            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.EndDate)
                .HasColumnName("EndDate");
            
            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.Reason)
                .HasColumnName("Reason");
            
            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.Status)
                .HasColumnName("Status");
            
            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.ApprovedBy)
                .HasColumnName("ApprovedBy");
            
            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.ApprovalDate)
                .HasColumnName("ApprovalDate");
            
            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.CreatedDate)
                .HasColumnName("CreatedDate");
        }
    }
}

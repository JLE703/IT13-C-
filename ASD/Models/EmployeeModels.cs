namespace ASD.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string FullName => $"{FirstName} {LastName}";
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Position { get; set; }
        public string? Department { get; set; }
        public string? EmploymentType { get; set; }
        public string? WorkSchedule { get; set; }
        public DateTime? JoiningDate { get; set; }
        public bool IsActive { get; set; }
        public string? PhotoUrl { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? MaritalStatus { get; set; }
        public string? BloodGroup { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactNumber { get; set; }
        public string? ManagerName { get; set; }
        public string? JobDescription { get; set; }
    }

    public class Document
    {
        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public string FileType { get; set; } = null!;
        public string DocumentType { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime UploadDate { get; set; }
        public string UploadedBy { get; set; } = null!;
    }

    public class LeaveBalance
    {
        public int LeaveBalanceId { get; set; }
        public string? EmployeeId { get; set; }
        public string LeaveType { get; set; } = null!;
        public int TotalDays { get; set; }
        public int UsedDays { get; set; }
        public int RemainingDays { get; set; }
        public int Year { get; set; }
        
        // Calculated property for compatibility
        public int PendingDays => RemainingDays;
        public int AvailableDays => RemainingDays;
    }

    public class LeaveRequest
    {
        public int LeaveRequestId { get; set; }
        public string? EmployeeId { get; set; }
        public string LeaveType { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? Reason { get; set; }
        public string Status { get; set; } = null!;
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        // Calculated property for Days
        public int Days => (int)(EndDate - StartDate).TotalDays + 1;
        
        // Notes property - not mapped to database, just for UI binding
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string? Notes 
        { 
            get => Reason;
            set => Reason = value;
        }
    }

    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public bool IsImportant { get; set; }
        public string CreatedBy { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string UpdatedBy { get; set; } = null!;
        public DateTime? UpdatedAt { get; set; }
    }

    public class ActivityLog
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Details { get; set; } = null!;
        public string ActionType { get; set; } = null!;
        public DateTime Timestamp { get; set; }
        public string PerformedBy { get; set; } = null!;
    }

    public class Skill
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Category { get; set; } = null!;
        public int ProficiencyLevel { get; set; }
        public decimal YearsOfExperience { get; set; }
    }

    public class AttendanceStats
    {
        public int TotalEmployees { get; set; }
        public int PresentToday { get; set; }
        public int LateToday { get; set; }
        public int OnLeaveToday { get; set; }
        public int AbsentToday { get; set; }
        public decimal PresentPercentageToday { get; set; }
        public decimal LatePercentageToday { get; set; }
        public decimal LeavePercentageToday { get; set; }
        public decimal AbsentPercentageToday { get; set; }
    }

    public class ActivityItem
    {
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }

    public class LeaveItem
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string LeaveType { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class AttendanceRecord
    {
        public int AttendanceId { get; set; }
        public string EmployeeId { get; set; } = null!;
        public DateTime? AttendanceDate { get; set; }
        public string? TimeIn { get; set; }
        public string? TimeOut { get; set; }
        public string? Status { get; set; }
        public bool IsLate { get; set; }
        public int LateMinutes { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool IsVerified { get; set; } = false;
        public DateTime? VerifiedDate { get; set; }
    }
}

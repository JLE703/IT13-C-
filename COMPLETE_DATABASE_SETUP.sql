-- ============================================
-- EMIS DATABASE - COMPLETE SETUP SCRIPT
-- ============================================
-- This script creates the complete EMIS database with all tables and sample data
-- Run this in SQL Server Management Studio

-- ============================================
-- 1. DROP EXISTING DATABASE (IF EXISTS)
-- ============================================

-- Drop existing database completely
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'EMIS_DB')
BEGIN
    ALTER DATABASE EMIS_DB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE EMIS_DB;
    PRINT 'Existing EMIS_DB database dropped successfully.';
END
GO

-- ============================================
-- 2. CREATE NEW DATABASE
-- ============================================

-- Create new database
CREATE DATABASE EMIS_DB;
PRINT 'New EMIS_DB database created successfully.';
GO

USE EMIS_DB;
GO

-- ============================================
-- 3. CREATE TABLES
-- ============================================

-- Employees Table
CREATE TABLE Employees (
    Id INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId NVARCHAR(50) UNIQUE NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    Phone NVARCHAR(20),
    Position NVARCHAR(100),
    Department NVARCHAR(100),
    EmploymentType NVARCHAR(50),
    WorkSchedule NVARCHAR(50),
    JoiningDate DATE,
    PhotoUrl NVARCHAR(500),
    Gender NVARCHAR(20),
    MaritalStatus NVARCHAR(20),
    BloodGroup NVARCHAR(10),
    Address NVARCHAR(200),
    City NVARCHAR(100),
    State NVARCHAR(100),
    Country NVARCHAR(100),
    PostalCode NVARCHAR(20),
    EmergencyContactName NVARCHAR(100),
    EmergencyContactNumber NVARCHAR(20),
    ManagerName NVARCHAR(100),
    JobDescription NVARCHAR(MAX),
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    ModifiedDate DATETIME DEFAULT GETDATE()
);

GO

-- Attendance Records Table
CREATE TABLE AttendanceRecords (
    AttendanceId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId NVARCHAR(50) NOT NULL,
    AttendanceDate DATE NOT NULL,
    TimeIn NVARCHAR(20),
    TimeOut NVARCHAR(20),
    Status NVARCHAR(50),
    IsLate BIT DEFAULT 0,
    LateMinutes INT DEFAULT 0,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);

GO

-- Documents Table
CREATE TABLE Documents (
    DocumentId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId NVARCHAR(50) NOT NULL,
    FileName NVARCHAR(200),
    FileType NVARCHAR(50),
    DocumentType NVARCHAR(100),
    Description NVARCHAR(MAX),
    UploadDate DATETIME DEFAULT GETDATE(),
    UploadedBy NVARCHAR(100),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);

GO

-- Leave Balances Table
CREATE TABLE LeaveBalances (
    LeaveBalanceId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId NVARCHAR(50) NOT NULL,
    LeaveType NVARCHAR(100),
    TotalDays INT,
    UsedDays INT DEFAULT 0,
    RemainingDays INT,
    Year INT,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);

GO

-- Leave Requests Table
CREATE TABLE LeaveRequests (
    LeaveRequestId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId NVARCHAR(50) NOT NULL,
    LeaveType NVARCHAR(100),
    StartDate DATE,
    EndDate DATE,
    Status NVARCHAR(50),
    Notes NVARCHAR(MAX),
    ApprovedBy NVARCHAR(100),
    ApprovedDate DATETIME,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);

GO

-- Notes Table
CREATE TABLE Notes (
    NoteId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId NVARCHAR(50) NOT NULL,
    Title NVARCHAR(200),
    Content NVARCHAR(MAX),
    CreatedDate DATETIME DEFAULT GETDATE(),
    CreatedBy NVARCHAR(100),
    UpdatedDate DATETIME,
    UpdatedBy NVARCHAR(100),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);

GO

-- Activity Logs Table
CREATE TABLE ActivityLogs (
    ActivityLogId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId NVARCHAR(50),
    Title NVARCHAR(200),
    Description NVARCHAR(MAX),
    Details NVARCHAR(MAX),
    ActionType NVARCHAR(100),
    PerformedBy NVARCHAR(100),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);

GO

-- Skills Table
CREATE TABLE Skills (
    SkillId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId NVARCHAR(50) NOT NULL,
    Name NVARCHAR(100),
    Category NVARCHAR(100),
    Level NVARCHAR(50),
    YearsOfExperience INT,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);

GO

-- ============================================
-- 4. CREATE INDEXES FOR PERFORMANCE
-- ============================================

CREATE INDEX IX_Employees_Department ON Employees(Department);
CREATE INDEX IX_Employees_Email ON Employees(Email);
CREATE INDEX IX_AttendanceRecords_EmployeeId ON AttendanceRecords(EmployeeId);
CREATE INDEX IX_AttendanceRecords_Date ON AttendanceRecords(AttendanceDate);
CREATE INDEX IX_LeaveRequests_EmployeeId ON LeaveRequests(EmployeeId);
CREATE INDEX IX_ActivityLogs_EmployeeId ON ActivityLogs(EmployeeId);

GO

-- ============================================
-- 5. INSERT SAMPLE DATA - EMPLOYEES
-- ============================================

INSERT INTO Employees (EmployeeId, FirstName, LastName, Email, Phone, Position, Department, EmploymentType, WorkSchedule, JoiningDate, PhotoUrl, Gender, MaritalStatus, BloodGroup, Address, City, State, Country, PostalCode, EmergencyContactName, EmergencyContactNumber, ManagerName, JobDescription, IsActive)
VALUES 
('EMP001', 'John', 'Doe', 'john.doe@company.com', '+1-555-0101', 'Senior Developer', 'IT', 'Full-time', '9AM-5PM', '2022-01-15', 'https://via.placeholder.com/150', 'Male', 'Married', 'O+', '123 Main St', 'New York', 'NY', 'USA', '10001', 'Jane Doe', '+1-555-0102', 'Mike Johnson', 'Develop and maintain software applications', 1),
('EMP002', 'Jane', 'Smith', 'jane.smith@company.com', '+1-555-0103', 'HR Manager', 'Human Resources', 'Full-time', '9AM-5PM', '2021-06-20', 'https://via.placeholder.com/150', 'Female', 'Single', 'A+', '456 Oak Ave', 'Los Angeles', 'CA', 'USA', '90001', 'John Smith', '+1-555-0104', 'Sarah Wilson', 'Manage HR operations and employee relations', 1),
('EMP003', 'Mike', 'Johnson', 'mike.johnson@company.com', '+1-555-0105', 'Finance Manager', 'Finance', 'Full-time', '9AM-5PM', '2020-03-10', 'https://via.placeholder.com/150', 'Male', 'Married', 'B+', '789 Pine Rd', 'Chicago', 'IL', 'USA', '60601', 'Emily Johnson', '+1-555-0106', 'Robert Brown', 'Manage financial operations and budgets', 1),
('EMP004', 'Sarah', 'Williams', 'sarah.williams@company.com', '+1-555-0107', 'Marketing Manager', 'Marketing', 'Full-time', '9AM-5PM', '2021-08-05', 'https://via.placeholder.com/150', 'Female', 'Married', 'B-', '321 Elm St', 'Houston', 'TX', 'USA', '77001', 'David Williams', '+1-555-0108', 'Lisa Anderson', 'Lead marketing campaigns and strategy', 1),
('EMP005', 'David', 'Brown', 'david.brown@company.com', '+1-555-0109', 'Operations Manager', 'Operations', 'Full-time', '9AM-5PM', '2020-11-12', 'https://via.placeholder.com/150', 'Male', 'Single', 'AB+', '654 Oak St', 'Phoenix', 'AZ', 'USA', '85001', 'Michael Brown', '+1-555-0110', 'James Wilson', 'Oversee daily operations and logistics', 1),
('EMP006', 'Emily', 'Davis', 'emily.davis@company.com', '+1-555-0111', 'Junior Developer', 'IT', 'Full-time', '9AM-5PM', '2023-02-01', 'https://via.placeholder.com/150', 'Female', 'Single', 'O-', '987 Pine Ave', 'Philadelphia', 'PA', 'USA', '19101', 'Robert Davis', '+1-555-0112', 'John Doe', 'Develop web applications and features', 1),
('EMP007', 'Robert', 'Wilson', 'robert.wilson@company.com', '+1-555-0113', 'Accountant', 'Finance', 'Full-time', '9AM-5PM', '2021-05-18', 'https://via.placeholder.com/150', 'Male', 'Married', 'A+', '159 Maple Rd', 'San Antonio', 'TX', 'USA', '78201', 'Patricia Wilson', '+1-555-0114', 'Mike Johnson', 'Handle accounting and financial records', 1),
('EMP008', 'Lisa', 'Anderson', 'lisa.anderson@company.com', '+1-555-0115', 'HR Specialist', 'Human Resources', 'Full-time', '9AM-5PM', '2022-03-22', 'https://via.placeholder.com/150', 'Female', 'Single', 'AB-', '753 Cedar Ln', 'San Diego', 'CA', 'USA', '92101', 'Thomas Anderson', '+1-555-0116', 'Jane Smith', 'Recruit and onboard new employees', 1),
('EMP009', 'James', 'Taylor', 'james.taylor@company.com', '+1-555-0117', 'Content Writer', 'Marketing', 'Full-time', '9AM-5PM', '2023-01-10', 'https://via.placeholder.com/150', 'Male', 'Single', 'B+', '456 Birch St', 'Dallas', 'TX', 'USA', '75201', 'Charles Taylor', '+1-555-0118', 'Sarah Williams', 'Create marketing content and campaigns', 1),
('EMP010', 'Patricia', 'Martinez', 'patricia.martinez@company.com', '+1-555-0119', 'Operations Coordinator', 'Operations', 'Full-time', '9AM-5PM', '2022-07-15', 'https://via.placeholder.com/150', 'Female', 'Married', 'O+', '852 Spruce Ave', 'Austin', 'TX', 'USA', '78701', 'Carlos Martinez', '+1-555-0120', 'David Brown', 'Coordinate operational activities', 1);

GO

-- ============================================
-- 6. INSERT SAMPLE DATA - ATTENDANCE
-- ============================================

INSERT INTO AttendanceRecords (EmployeeId, AttendanceDate, TimeIn, TimeOut, Status, IsLate, LateMinutes)
VALUES 
('EMP001', CAST(GETDATE() AS DATE), '08:55', '17:30', 'Present', 0, 0),
('EMP002', CAST(GETDATE() AS DATE), '09:05', '17:45', 'Present', 1, 5),
('EMP003', CAST(GETDATE() AS DATE), '09:00', '17:00', 'Present', 0, 0),
('EMP004', CAST(GETDATE() AS DATE), '08:50', '17:15', 'Present', 0, 0),
('EMP005', CAST(GETDATE() AS DATE), '09:30', '18:00', 'Present', 1, 30),
('EMP006', CAST(GETDATE() AS DATE), '09:00', '17:30', 'Present', 0, 0),
('EMP007', CAST(GETDATE() AS DATE), '08:45', '17:00', 'Present', 0, 0),
('EMP008', CAST(GETDATE() AS DATE), '09:15', '17:45', 'Present', 1, 15),
('EMP009', CAST(GETDATE() AS DATE), '09:00', '17:30', 'Present', 0, 0),
('EMP010', CAST(GETDATE() AS DATE), '08:55', '17:15', 'Present', 0, 0);

GO

-- ============================================
-- 7. INSERT SAMPLE DATA - LEAVE BALANCES
-- ============================================

INSERT INTO LeaveBalances (EmployeeId, LeaveType, TotalDays, UsedDays, RemainingDays, Year)
VALUES 
('EMP001', 'Annual Leave', 20, 5, 15, 2025),
('EMP002', 'Annual Leave', 20, 3, 17, 2025),
('EMP003', 'Annual Leave', 20, 8, 12, 2025),
('EMP004', 'Annual Leave', 20, 2, 18, 2025),
('EMP005', 'Annual Leave', 20, 6, 14, 2025),
('EMP006', 'Annual Leave', 20, 1, 19, 2025),
('EMP007', 'Annual Leave', 20, 4, 16, 2025),
('EMP008', 'Annual Leave', 20, 0, 20, 2025),
('EMP009', 'Annual Leave', 20, 7, 13, 2025),
('EMP010', 'Annual Leave', 20, 2, 18, 2025);

GO

-- ============================================
-- 8. INSERT SAMPLE DATA - SKILLS
-- ============================================

INSERT INTO Skills (EmployeeId, Name, Category, Level, YearsOfExperience)
VALUES 
('EMP001', 'C#', 'Programming', 'Expert', 8),
('EMP001', 'SQL Server', 'Database', 'Expert', 7),
('EMP002', 'HR Management', 'Human Resources', 'Expert', 10),
('EMP002', 'Recruitment', 'Human Resources', 'Expert', 9),
('EMP003', 'Financial Analysis', 'Finance', 'Expert', 12),
('EMP003', 'Budgeting', 'Finance', 'Expert', 11),
('EMP004', 'Digital Marketing', 'Marketing', 'Advanced', 6),
('EMP004', 'Social Media', 'Marketing', 'Advanced', 5),
('EMP005', 'Supply Chain', 'Operations', 'Expert', 9),
('EMP005', 'Logistics', 'Operations', 'Advanced', 8);

GO

-- ============================================
-- 9. INSERT SAMPLE DATA - ACTIVITY LOGS
-- ============================================

INSERT INTO ActivityLogs (EmployeeId, Title, Description, Details, ActionType, PerformedBy)
VALUES 
('EMP001', 'Employee Created', 'New employee record created', 'John Doe added to system', 'CREATE', 'Admin'),
('EMP002', 'Leave Request Approved', 'Annual leave request approved', 'Approved 5 days leave', 'APPROVE', 'Jane Smith'),
('EMP003', 'Attendance Recorded', 'Daily attendance marked', 'Present - 9:00 AM', 'RECORD', 'System'),
('EMP004', 'Profile Updated', 'Employee profile information updated', 'Updated contact information', 'UPDATE', 'Admin'),
('EMP005', 'Document Uploaded', 'Employee document uploaded', 'Certification document added', 'UPLOAD', 'HR'),
('EMP006', 'Skill Added', 'New skill added to employee profile', 'Added Python skill', 'ADD', 'Admin'),
('EMP007', 'Performance Review', 'Annual performance review completed', 'Rating: 4.5/5', 'REVIEW', 'Manager'),
('EMP008', 'Training Completed', 'Employee completed training program', 'Completed HR training', 'COMPLETE', 'HR'),
('EMP009', 'Promotion', 'Employee promoted to new position', 'Promoted to Senior Writer', 'PROMOTE', 'Manager'),
('EMP010', 'Attendance Alert', 'Attendance alert generated', 'Multiple late arrivals', 'ALERT', 'System');

GO

-- ============================================
-- 10. VERIFICATION QUERIES
-- ============================================

PRINT '========================================';
PRINT 'DATABASE SETUP COMPLETE';
PRINT '========================================';
PRINT '';

PRINT 'Total Employees: ';
SELECT COUNT(*) FROM Employees;

PRINT 'Total Attendance Records: ';
SELECT COUNT(*) FROM AttendanceRecords;

PRINT 'Total Leave Balances: ';
SELECT COUNT(*) FROM LeaveBalances;

PRINT 'Total Skills: ';
SELECT COUNT(*) FROM Skills;

PRINT 'Total Activity Logs: ';
SELECT COUNT(*) FROM ActivityLogs;

PRINT '';
PRINT 'All Employees:';
SELECT EmployeeId, FirstName, LastName, Department, Position FROM Employees ORDER BY EmployeeId;

PRINT '';
PRINT 'Today''s Attendance:';
SELECT e.EmployeeId, e.FirstName, e.LastName, a.TimeIn, a.TimeOut, a.Status, a.IsLate, a.LateMinutes
FROM Employees e
LEFT JOIN AttendanceRecords a ON e.EmployeeId = a.EmployeeId
WHERE CAST(a.AttendanceDate AS DATE) = CAST(GETDATE() AS DATE)
ORDER BY e.EmployeeId;

PRINT '';
PRINT 'Employees by Department:';
SELECT Department, COUNT(*) as EmployeeCount FROM Employees GROUP BY Department ORDER BY Department;

PRINT '';
PRINT '========================================';
PRINT 'DATABASE IS READY TO USE!';
PRINT '========================================';

GO

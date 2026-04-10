-- ============================================
-- FRESH DATABASE SETUP - CLEAN START
-- ============================================
-- This script will drop and recreate the EMIS_DB database from scratch

-- First, disconnect all connections to EMIS_DB
USE master;
GO

-- Drop the database if it exists
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'EMIS_DB')
BEGIN
    ALTER DATABASE EMIS_DB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE EMIS_DB;
    PRINT 'EMIS_DB database dropped successfully.';
END
GO

-- Wait a moment for cleanup
WAITFOR DELAY '00:00:02';
GO

-- Create new database
CREATE DATABASE EMIS_DB;
PRINT 'New EMIS_DB database created successfully.';
GO

USE EMIS_DB;
GO

-- ============================================
-- CREATE USERS TABLE
-- ============================================
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Email NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    FirstName NVARCHAR(100),
    LastName NVARCHAR(100),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    LastLoginAt DATETIME NULL
);
PRINT 'Users table created successfully.';
GO

-- ============================================
-- CREATE EMPLOYEES TABLE
-- ============================================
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
    DateOfBirth DATE,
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
PRINT 'Employees table created successfully.';
GO

-- ============================================
-- CREATE ATTENDANCE RECORDS TABLE
-- ============================================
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
PRINT 'AttendanceRecords table created successfully.';
GO

-- ============================================
-- CREATE DOCUMENTS TABLE
-- ============================================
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
PRINT 'Documents table created successfully.';
GO

-- ============================================
-- CREATE LEAVE BALANCES TABLE
-- ============================================
CREATE TABLE LeaveBalances (
    LeaveBalanceId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId NVARCHAR(50) NOT NULL,
    LeaveType NVARCHAR(50),
    TotalDays INT,
    UsedDays INT,
    RemainingDays INT,
    Year INT,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);
PRINT 'LeaveBalances table created successfully.';
GO

-- ============================================
-- CREATE LEAVE REQUESTS TABLE
-- ============================================
CREATE TABLE LeaveRequests (
    LeaveRequestId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId NVARCHAR(50) NOT NULL,
    LeaveType NVARCHAR(50),
    StartDate DATE,
    EndDate DATE,
    Reason NVARCHAR(MAX),
    Status NVARCHAR(50),
    ApprovedBy NVARCHAR(100),
    ApprovalDate DATETIME,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);
PRINT 'LeaveRequests table created successfully.';
GO

-- ============================================
-- CREATE NOTES TABLE
-- ============================================
CREATE TABLE Notes (
    NoteId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId NVARCHAR(50) NOT NULL,
    NoteContent NVARCHAR(MAX),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);
PRINT 'Notes table created successfully.';
GO

-- ============================================
-- CREATE ACTIVITY LOGS TABLE
-- ============================================
CREATE TABLE ActivityLogs (
    ActivityLogId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT,
    Action NVARCHAR(100),
    Description NVARCHAR(MAX),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);
PRINT 'ActivityLogs table created successfully.';
GO

-- ============================================
-- CREATE SKILLS TABLE
-- ============================================
CREATE TABLE Skills (
    SkillId INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId NVARCHAR(50) NOT NULL,
    SkillName NVARCHAR(100),
    ProficiencyLevel NVARCHAR(50),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);
PRINT 'Skills table created successfully.';
GO

-- ============================================
-- INSERT TEST DATA
-- ============================================

-- Insert test user
INSERT INTO Users (Email, PasswordHash, FirstName, LastName, IsActive, CreatedAt)
VALUES ('testuser@example.com', 'test_hash_12345', 'Test', 'User', 1, GETDATE());
PRINT 'Test user inserted.';
GO

-- Insert sample employees
INSERT INTO Employees (EmployeeId, FirstName, LastName, Email, Phone, Position, Department, EmploymentType, WorkSchedule, JoiningDate, DateOfBirth, Gender, MaritalStatus, BloodGroup, Address, City, State, Country, PostalCode, EmergencyContactName, EmergencyContactNumber, ManagerName, JobDescription, IsActive)
VALUES 
('EMP001', 'John', 'Doe', 'john.doe@company.com', '555-0001', 'Manager', 'IT', 'Full-Time', '9-5', '2020-01-15', '1990-05-20', 'Male', 'Married', 'O+', '123 Main St', 'New York', 'NY', 'USA', '10001', 'Jane Doe', '555-1001', 'CEO', 'IT Manager', 1),
('EMP002', 'Jane', 'Smith', 'jane.smith@company.com', '555-0002', 'Developer', 'IT', 'Full-Time', '9-5', '2021-03-10', '1992-08-15', 'Female', 'Single', 'A+', '456 Oak Ave', 'New York', 'NY', 'USA', '10002', 'John Doe', '555-1002', 'John Doe', 'Senior Developer', 1),
('EMP003', 'Bob', 'Johnson', 'bob.johnson@company.com', '555-0003', 'Analyst', 'Finance', 'Full-Time', '9-5', '2019-06-20', '1988-12-10', 'Male', 'Married', 'B+', '789 Pine Rd', 'Boston', 'MA', 'USA', '02101', 'Alice Johnson', '555-1003', 'CFO', 'Financial Analyst', 1),
('EMP004', 'Alice', 'Williams', 'alice.williams@company.com', '555-0004', 'HR Specialist', 'HR', 'Full-Time', '9-5', '2020-09-05', '1991-03-25', 'Female', 'Single', 'AB+', '321 Elm St', 'Boston', 'MA', 'USA', '02102', 'Bob Williams', '555-1004', 'HR Manager', 'HR Specialist', 1),
('EMP005', 'Charlie', 'Brown', 'charlie.brown@company.com', '555-0005', 'Sales Rep', 'Sales', 'Full-Time', '9-5', '2021-01-12', '1993-07-30', 'Male', 'Married', 'O-', '654 Maple Dr', 'Chicago', 'IL', 'USA', '60601', 'Carol Brown', '555-1005', 'Sales Manager', 'Sales Representative', 1);
PRINT 'Sample employees inserted.';
GO

-- Insert sample attendance records
INSERT INTO AttendanceRecords (EmployeeId, AttendanceDate, TimeIn, TimeOut, Status, IsLate, LateMinutes)
VALUES 
('EMP001', CAST(GETDATE() AS DATE), '09:00', '17:00', 'Present', 0, 0),
('EMP002', CAST(GETDATE() AS DATE), '09:15', '17:30', 'Present', 1, 15),
('EMP003', CAST(GETDATE() AS DATE), '09:00', '17:00', 'Present', 0, 0),
('EMP004', CAST(GETDATE() AS DATE), '09:00', '17:00', 'Present', 0, 0),
('EMP005', CAST(GETDATE() AS DATE), '10:00', NULL, 'Present', 1, 60);
PRINT 'Sample attendance records inserted.';
GO

PRINT '========================================';
PRINT 'DATABASE SETUP COMPLETE';
PRINT '========================================';
PRINT 'All tables created and populated with sample data.';
PRINT 'Database is ready to use!';
GO

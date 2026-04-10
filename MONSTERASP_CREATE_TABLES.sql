-- MonsterASP.NET Database Setup Script
-- Run this script in WebMSQL to create all required tables
-- Database: db35293 on db35293.databaseasp.net
-- NOTE: This script does NOT include CREATE USER or other forbidden commands
-- Those are handled by MonsterASP.NET's database user management

-- ============================================
-- CREATE TABLES
-- ============================================

-- Create Users Table (Application Users, NOT SQL Server Users)
CREATE TABLE [Users] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [Email] NVARCHAR(256) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [FirstName] NVARCHAR(100),
    [LastName] NVARCHAR(100),
    [IsActive] BIT DEFAULT 1,
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create Departments Table
CREATE TABLE [Departments] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [DepartmentName] NVARCHAR(100) NOT NULL UNIQUE,
    [DepartmentCode] NVARCHAR(50),
    [Icon] NVARCHAR(50),
    [Description] NVARCHAR(500),
    [IsActive] BIT DEFAULT 1,
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create Employees Table
CREATE TABLE [Employees] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50) NOT NULL UNIQUE,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [Email] NVARCHAR(256),
    [PhoneNumber] NVARCHAR(20),
    [Position] NVARCHAR(100),
    [Department] NVARCHAR(100),
    [EmploymentType] NVARCHAR(50),
    [WorkSchedule] NVARCHAR(50),
    [JoiningDate] DATE,
    [Salary] DECIMAL(18,2),
    [IsActive] BIT DEFAULT 1,
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create AttendanceRecords Table
CREATE TABLE [AttendanceRecords] (
    [AttendanceId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50) NOT NULL,
    [EmployeeName] NVARCHAR(200),
    [AttendanceDate] DATE NOT NULL,
    [TimeIn] TIME,
    [TimeOut] TIME,
    [Status] NVARCHAR(50),
    [LateMinutes] INT DEFAULT 0,
    [IsVerified] BIT DEFAULT 0,
    [VerifiedDate] DATETIME2,
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create LeaveRequests Table
CREATE TABLE [LeaveRequests] (
    [LeaveRequestId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50) NOT NULL,
    [EmployeeName] NVARCHAR(200),
    [LeaveType] NVARCHAR(50),
    [StartDate] DATE NOT NULL,
    [EndDate] DATE NOT NULL,
    [Days] INT,
    [Reason] NVARCHAR(500),
    [Status] NVARCHAR(50) DEFAULT 'Pending',
    [ApprovedBy] NVARCHAR(100),
    [ApprovalDate] DATETIME2,
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create LeaveBalances Table
CREATE TABLE [LeaveBalances] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50) NOT NULL UNIQUE,
    [EmployeeName] NVARCHAR(200),
    [TotalLeave] INT DEFAULT 15,
    [UsedLeave] INT DEFAULT 0,
    [RemainingLeave] INT DEFAULT 15,
    [Year] INT,
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create Payrolls Table
CREATE TABLE [Payrolls] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50) NOT NULL,
    [EmployeeName] NVARCHAR(200),
    [PayrollPeriod] NVARCHAR(50),
    [BasicSalary] DECIMAL(18,2),
    [Allowances] DECIMAL(18,2) DEFAULT 0,
    [Deductions] DECIMAL(18,2) DEFAULT 0,
    [Tax] DECIMAL(18,2) DEFAULT 0,
    [NetSalary] DECIMAL(18,2),
    [Status] NVARCHAR(50) DEFAULT 'Pending',
    [Remarks] NVARCHAR(500),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create Budgets Table
CREATE TABLE [Budgets] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [DepartmentName] NVARCHAR(100),
    [AllocatedAmount] DECIMAL(18,2),
    [SpentAmount] DECIMAL(18,2) DEFAULT 0,
    [FiscalYear] NVARCHAR(50),
    [Status] NVARCHAR(50),
    [Notes] NVARCHAR(500),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create Transactions Table
CREATE TABLE [Transactions] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [TransactionDate] DATE NOT NULL,
    [TransactionType] NVARCHAR(50),
    [Category] NVARCHAR(100),
    [Amount] DECIMAL(18,2),
    [FromAccount] NVARCHAR(100),
    [ToAccount] NVARCHAR(100),
    [ReferenceNumber] NVARCHAR(100),
    [Status] NVARCHAR(50),
    [Description] NVARCHAR(500),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create Cashiers Table
CREATE TABLE [Cashiers] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [CashierId] NVARCHAR(50) NOT NULL UNIQUE,
    [FirstName] NVARCHAR(100),
    [LastName] NVARCHAR(100),
    [Email] NVARCHAR(256) UNIQUE,
    [PhoneNumber] NVARCHAR(20),
    [Department] NVARCHAR(100),
    [Position] NVARCHAR(100),
    [FloatAmount] DECIMAL(18,2) DEFAULT 0,
    [Status] NVARCHAR(50),
    [HireDate] DATE,
    [Remarks] NVARCHAR(500),
    [IsActive] BIT DEFAULT 1,
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create CashierTransactions Table
CREATE TABLE [CashierTransactions] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [CashierId] NVARCHAR(50),
    [CashierName] NVARCHAR(200),
    [TransactionDate] DATE,
    [TransactionType] NVARCHAR(50),
    [Category] NVARCHAR(100),
    [Amount] DECIMAL(18,2),
    [ReferenceNumber] NVARCHAR(100),
    [PaymentMethod] NVARCHAR(50),
    [Description] NVARCHAR(500),
    [Status] NVARCHAR(50),
    [ReceiptNumber] NVARCHAR(100),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create CashierReconciliations Table
CREATE TABLE [CashierReconciliations] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [CashierId] NVARCHAR(50),
    [CashierName] NVARCHAR(200),
    [ReconciliationDate] DATE,
    [OpeningBalance] DECIMAL(18,2),
    [TotalCashIn] DECIMAL(18,2),
    [TotalCashOut] DECIMAL(18,2),
    [ExpectedBalance] DECIMAL(18,2),
    [ActualBalance] DECIMAL(18,2),
    [Variance] DECIMAL(18,2),
    [Status] NVARCHAR(50),
    [Notes] NVARCHAR(500),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create Documents Table
CREATE TABLE [Documents] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50),
    [DocumentName] NVARCHAR(200),
    [DocumentPath] NVARCHAR(500),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create Notes Table
CREATE TABLE [Notes] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50),
    [NoteContent] NVARCHAR(MAX),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create ActivityLogs Table
CREATE TABLE [ActivityLogs] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [UserId] INT,
    [Action] NVARCHAR(200),
    [Details] NVARCHAR(MAX),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create Skills Table
CREATE TABLE [Skills] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50),
    [SkillName] NVARCHAR(100),
    [Proficiency] NVARCHAR(50),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create Deductions Table
CREATE TABLE [Deductions] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50),
    [DeductionType] NVARCHAR(100),
    [Amount] DECIMAL(18,2),
    [Reason] NVARCHAR(500),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create SalaryPayments Table
CREATE TABLE [SalaryPayments] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50),
    [PaymentDate] DATE,
    [Amount] DECIMAL(18,2),
    [Status] NVARCHAR(50),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- ============================================
-- CREATE INDEXES FOR PERFORMANCE
-- ============================================

CREATE INDEX IX_Employees_EmployeeId ON Employees(EmployeeId);
CREATE INDEX IX_AttendanceRecords_EmployeeId ON AttendanceRecords(EmployeeId);
CREATE INDEX IX_AttendanceRecords_Date ON AttendanceRecords(AttendanceDate);
CREATE INDEX IX_LeaveRequests_EmployeeId ON LeaveRequests(EmployeeId);
CREATE INDEX IX_Payrolls_EmployeeId ON Payrolls(EmployeeId);
CREATE INDEX IX_Users_Email ON Users(Email);

-- ============================================
-- TABLES CREATED SUCCESSFULLY
-- ============================================
-- All 18 tables have been created with proper indexes
-- Ready for data insertion

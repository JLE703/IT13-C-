# MonsterASP.NET Deployment - Complete Steps

## ✅ Configuration Complete
Your application is now configured to use MonsterASP.NET's online database.

**Database Details:**
- Server: db35293.databaseasp.net
- Port: 1433
- Database: db35293
- Username: db35293
- Password: Jm9-b+F5_8kQ

## Step 1: Create Database Tables on MonsterASP.NET

Since direct connection from your local machine times out, use MonsterASP.NET's WebMSQL tool:

1. **Log in to MonsterASP.NET Control Panel**
   - Go to: https://www.monsterasp.net
   - Login with your account

2. **Access WebMSQL**
   - In the control panel, find "WebMSQL" or "Database Tools"
   - Click "Open" or "Launch"

3. **Run Migration Script**
   - Copy the SQL script below
   - Paste it into WebMSQL
   - Execute it to create all tables

### SQL Script to Create All Tables

```sql
-- Create Users Table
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

-- Create other required tables
CREATE TABLE [Documents] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50),
    [DocumentName] NVARCHAR(200),
    [DocumentPath] NVARCHAR(500),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

CREATE TABLE [Notes] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50),
    [NoteContent] NVARCHAR(MAX),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

CREATE TABLE [ActivityLogs] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [UserId] INT,
    [Action] NVARCHAR(200),
    [Details] NVARCHAR(MAX),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

CREATE TABLE [Skills] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50),
    [SkillName] NVARCHAR(100),
    [Proficiency] NVARCHAR(50),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

CREATE TABLE [Deductions] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50),
    [DeductionType] NVARCHAR(100),
    [Amount] DECIMAL(18,2),
    [Reason] NVARCHAR(500),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

CREATE TABLE [SalaryPayments] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] NVARCHAR(50),
    [PaymentDate] DATE,
    [Amount] DECIMAL(18,2),
    [Status] NVARCHAR(50),
    [CreatedDate] DATETIME2 DEFAULT GETUTCDATE()
);

-- Create indexes for better performance
CREATE INDEX IX_Employees_EmployeeId ON Employees(EmployeeId);
CREATE INDEX IX_AttendanceRecords_EmployeeId ON AttendanceRecords(EmployeeId);
CREATE INDEX IX_AttendanceRecords_Date ON AttendanceRecords(AttendanceDate);
CREATE INDEX IX_LeaveRequests_EmployeeId ON LeaveRequests(EmployeeId);
CREATE INDEX IX_Payrolls_EmployeeId ON Payrolls(EmployeeId);
CREATE INDEX IX_Users_Email ON Users(Email);
```

## Step 2: Insert Sample Data (Optional)

If you want to test with sample data, run this script in WebMSQL:

```sql
-- Insert sample admin user
INSERT INTO Users (Email, PasswordHash, FirstName, LastName, IsActive)
VALUES ('admin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Admin', 'User', 1);

-- Insert sample departments
INSERT INTO Departments (DepartmentName, DepartmentCode, Icon, IsActive)
VALUES 
('IT', 'IT', 'fa-laptop', 1),
('HR', 'HR', 'fa-users', 1),
('Finance', 'FIN', 'fa-money-bill', 1),
('Operations', 'OPS', 'fa-cogs', 1);

-- Insert sample employee
INSERT INTO Employees (EmployeeId, FirstName, LastName, Email, Position, Department, EmploymentType, WorkSchedule, JoiningDate, Salary, IsActive)
VALUES ('EMP001', 'John', 'Lee', 'johnlee11@gmail.com', 'Employee', 'IT', 'Full-Time', '9-5', CAST(GETDATE() AS DATE), 50000, 1);

-- Insert sample leave balance
INSERT INTO LeaveBalances (EmployeeId, EmployeeName, TotalLeave, UsedLeave, RemainingLeave, Year)
VALUES ('EMP001', 'John Lee', 15, 0, 15, YEAR(GETDATE()));
```

## Step 3: Build Your Application

```powershell
cd c:\Users\user\source\repos\ASD\ASD
dotnet build -c Release
```

## Step 4: Deploy to MonsterASP.NET

### Option A: Using FTP (Recommended)
1. Get FTP credentials from MonsterASP.NET control panel
2. Publish your application:
```powershell
dotnet publish -c Release -o "C:\Users\user\source\repos\ASD\ASD\bin\Release\publish"
```
3. Upload the contents of the `publish` folder to your MonsterASP.NET FTP server

### Option B: Using Git
1. Initialize git repository (if not already done)
2. Commit your code
3. Push to MonsterASP.NET's git repository (if they support it)

### Option C: Using MonsterASP.NET's Web Deploy
1. Check MonsterASP.NET control panel for Web Deploy option
2. Follow their deployment wizard

## Step 5: Test Your Application

1. Access your application at: `http://yourdomain.monsterasp.net`
2. Login with: `admin@example.com` / `password123`
3. Test all features

## Troubleshooting

### Connection Still Timing Out
- Verify database exists in MonsterASP.NET control panel
- Check that credentials are correct
- Ensure firewall allows outbound connections to port 1433

### Tables Not Found
- Run the SQL script again in WebMSQL
- Verify all CREATE TABLE statements executed successfully
- Check for any SQL errors in WebMSQL output

### Application Won't Start
- Check the application logs in MonsterASP.NET control panel
- Verify the connection string is correct
- Ensure all migrations have been applied

## Files Updated

✅ `appsettings.json` - Connection string configured
✅ `appsettings.Production.json` - Production settings created
✅ `MauiProgram.cs` - Retry logic added for connection resilience

## Next Steps

1. Log in to MonsterASP.NET control panel
2. Open WebMSQL
3. Run the SQL script to create tables
4. Build and publish your application
5. Upload to MonsterASP.NET FTP
6. Test your application

Your application is now ready for deployment! 🚀

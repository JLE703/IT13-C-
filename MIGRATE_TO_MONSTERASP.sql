-- Migration Script: Export EMIS_DB data for MonsterASP.NET
-- This script generates INSERT statements for all tables in EMIS_DB

-- Get all data from Employees table
SELECT 'INSERT INTO Employees (Id, EmployeeId, FirstName, LastName, Email, PhoneNumber, Position, Department, EmploymentType, WorkSchedule, JoiningDate, Salary, IsActive, CreatedDate, UpdatedDate) VALUES (' +
       CAST(Id AS VARCHAR(MAX)) + ', ''' + ISNULL(EmployeeId, '') + ''', ''' + ISNULL(FirstName, '') + ''', ''' + ISNULL(LastName, '') + ''', ''' + ISNULL(Email, '') + ''', ''' + ISNULL(PhoneNumber, '') + ''', ''' + ISNULL(Position, '') + ''', ''' + ISNULL(Department, '') + ''', ''' + ISNULL(EmploymentType, '') + ''', ''' + ISNULL(WorkSchedule, '') + ''', ''' + CONVERT(VARCHAR(10), JoiningDate, 120) + ''', ' + CAST(ISNULL(Salary, 0) AS VARCHAR(MAX)) + ', ' + CAST(CAST(IsActive AS INT) AS VARCHAR(1)) + ', ''' + CONVERT(VARCHAR(19), CreatedDate, 120) + ''', ''' + CONVERT(VARCHAR(19), UpdatedDate, 120) + ''');'
FROM EMIS_DB.dbo.Employees
ORDER BY Id;

-- Get all data from Departments table
SELECT 'INSERT INTO Departments (Id, DepartmentName, DepartmentCode, Icon, Description, IsActive, CreatedDate, UpdatedDate) VALUES (' +
       CAST(Id AS VARCHAR(MAX)) + ', ''' + ISNULL(DepartmentName, '') + ''', ''' + ISNULL(DepartmentCode, '') + ''', ''' + ISNULL(Icon, '') + ''', ''' + ISNULL(Description, '') + ''', ' + CAST(CAST(IsActive AS INT) AS VARCHAR(1)) + ', ''' + CONVERT(VARCHAR(19), CreatedDate, 120) + ''', ''' + CONVERT(VARCHAR(19), UpdatedDate, 120) + ''');'
FROM EMIS_DB.dbo.Departments
ORDER BY Id;

-- Get all data from Users table
SELECT 'INSERT INTO Users (Id, Email, PasswordHash, FirstName, LastName, IsActive, CreatedDate, UpdatedDate) VALUES (' +
       CAST(Id AS VARCHAR(MAX)) + ', ''' + ISNULL(Email, '') + ''', ''' + ISNULL(PasswordHash, '') + ''', ''' + ISNULL(FirstName, '') + ''', ''' + ISNULL(LastName, '') + ''', ' + CAST(CAST(IsActive AS INT) AS VARCHAR(1)) + ', ''' + CONVERT(VARCHAR(19), CreatedDate, 120) + ''', ''' + CONVERT(VARCHAR(19), UpdatedDate, 120) + ''');'
FROM EMIS_DB.dbo.Users
ORDER BY Id;

-- Get all data from AttendanceRecords table
SELECT 'INSERT INTO AttendanceRecords (Id, EmployeeId, EmployeeName, AttendanceDate, TimeIn, TimeOut, Status, LateMinutes, IsVerified, VerifiedDate, CreatedDate, UpdatedDate) VALUES (' +
       CAST(Id AS VARCHAR(MAX)) + ', ''' + ISNULL(EmployeeId, '') + ''', ''' + ISNULL(EmployeeName, '') + ''', ''' + CONVERT(VARCHAR(10), AttendanceDate, 120) + ''', ''' + ISNULL(CONVERT(VARCHAR(8), TimeIn, 108), '') + ''', ''' + ISNULL(CONVERT(VARCHAR(8), TimeOut, 108), '') + ''', ''' + ISNULL(Status, '') + ''', ' + CAST(ISNULL(LateMinutes, 0) AS VARCHAR(MAX)) + ', ' + CAST(CAST(ISNULL(IsVerified, 0) AS INT) AS VARCHAR(1)) + ', ' + CASE WHEN VerifiedDate IS NULL THEN 'NULL' ELSE '''' + CONVERT(VARCHAR(19), VerifiedDate, 120) + '''' END + ', ''' + CONVERT(VARCHAR(19), CreatedDate, 120) + ''', ''' + CONVERT(VARCHAR(19), UpdatedDate, 120) + ''');'
FROM EMIS_DB.dbo.AttendanceRecords
ORDER BY Id;

-- Get all data from LeaveRequests table
SELECT 'INSERT INTO LeaveRequests (Id, EmployeeId, EmployeeName, LeaveType, StartDate, EndDate, Days, Reason, Status, CreatedDate, UpdatedDate) VALUES (' +
       CAST(Id AS VARCHAR(MAX)) + ', ''' + ISNULL(EmployeeId, '') + ''', ''' + ISNULL(EmployeeName, '') + ''', ''' + ISNULL(LeaveType, '') + ''', ''' + CONVERT(VARCHAR(10), StartDate, 120) + ''', ''' + CONVERT(VARCHAR(10), EndDate, 120) + ''', ' + CAST(ISNULL(Days, 0) AS VARCHAR(MAX)) + ', ''' + ISNULL(Reason, '') + ''', ''' + ISNULL(Status, '') + ''', ''' + CONVERT(VARCHAR(19), CreatedDate, 120) + ''', ''' + CONVERT(VARCHAR(19), UpdatedDate, 120) + ''');'
FROM EMIS_DB.dbo.LeaveRequests
ORDER BY Id;

-- Get all data from Payrolls table
SELECT 'INSERT INTO Payrolls (Id, EmployeeId, EmployeeName, PayrollPeriod, BasicSalary, Allowances, Deductions, Tax, NetSalary, Status, Remarks, CreatedDate, UpdatedDate) VALUES (' +
       CAST(Id AS VARCHAR(MAX)) + ', ''' + ISNULL(EmployeeId, '') + ''', ''' + ISNULL(EmployeeName, '') + ''', ''' + ISNULL(PayrollPeriod, '') + ''', ' + CAST(ISNULL(BasicSalary, 0) AS VARCHAR(MAX)) + ', ' + CAST(ISNULL(Allowances, 0) AS VARCHAR(MAX)) + ', ' + CAST(ISNULL(Deductions, 0) AS VARCHAR(MAX)) + ', ' + CAST(ISNULL(Tax, 0) AS VARCHAR(MAX)) + ', ' + CAST(ISNULL(NetSalary, 0) AS VARCHAR(MAX)) + ', ''' + ISNULL(Status, '') + ''', ''' + ISNULL(Remarks, '') + ''', ''' + CONVERT(VARCHAR(19), CreatedDate, 120) + ''', ''' + CONVERT(VARCHAR(19), UpdatedDate, 120) + ''');'
FROM EMIS_DB.dbo.Payrolls
ORDER BY Id;

-- Get all data from Budgets table
SELECT 'INSERT INTO Budgets (Id, DepartmentName, AllocatedAmount, SpentAmount, FiscalYear, Status, Notes, CreatedDate, UpdatedDate) VALUES (' +
       CAST(Id AS VARCHAR(MAX)) + ', ''' + ISNULL(DepartmentName, '') + ''', ' + CAST(ISNULL(AllocatedAmount, 0) AS VARCHAR(MAX)) + ', ' + CAST(ISNULL(SpentAmount, 0) AS VARCHAR(MAX)) + ', ''' + ISNULL(FiscalYear, '') + ''', ''' + ISNULL(Status, '') + ''', ''' + ISNULL(Notes, '') + ''', ''' + CONVERT(VARCHAR(19), CreatedDate, 120) + ''', ''' + CONVERT(VARCHAR(19), UpdatedDate, 120) + ''');'
FROM EMIS_DB.dbo.Budgets
ORDER BY Id;

-- Get all data from Transactions table
SELECT 'INSERT INTO Transactions (Id, TransactionDate, TransactionType, Category, Amount, FromAccount, ToAccount, ReferenceNumber, Status, Description, CreatedDate, UpdatedDate) VALUES (' +
       CAST(Id AS VARCHAR(MAX)) + ', ''' + CONVERT(VARCHAR(10), TransactionDate, 120) + ''', ''' + ISNULL(TransactionType, '') + ''', ''' + ISNULL(Category, '') + ''', ' + CAST(ISNULL(Amount, 0) AS VARCHAR(MAX)) + ', ''' + ISNULL(FromAccount, '') + ''', ''' + ISNULL(ToAccount, '') + ''', ''' + ISNULL(ReferenceNumber, '') + ''', ''' + ISNULL(Status, '') + ''', ''' + ISNULL(Description, '') + ''', ''' + CONVERT(VARCHAR(19), CreatedDate, 120) + ''', ''' + CONVERT(VARCHAR(19), UpdatedDate, 120) + ''');'
FROM EMIS_DB.dbo.Transactions
ORDER BY Id;

-- Get all data from Cashiers table (if exists)
SELECT 'INSERT INTO Cashiers (Id, CashierId, FirstName, LastName, Email, PhoneNumber, Department, Position, FloatAmount, Status, HireDate, Remarks, IsActive, CreatedDate, UpdatedDate) VALUES (' +
       CAST(Id AS VARCHAR(MAX)) + ', ''' + ISNULL(CashierId, '') + ''', ''' + ISNULL(FirstName, '') + ''', ''' + ISNULL(LastName, '') + ''', ''' + ISNULL(Email, '') + ''', ''' + ISNULL(PhoneNumber, '') + ''', ''' + ISNULL(Department, '') + ''', ''' + ISNULL(Position, '') + ''', ' + CAST(ISNULL(FloatAmount, 0) AS VARCHAR(MAX)) + ', ''' + ISNULL(Status, '') + ''', ''' + CONVERT(VARCHAR(10), HireDate, 120) + ''', ''' + ISNULL(Remarks, '') + ''', ' + CAST(CAST(IsActive AS INT) AS VARCHAR(1)) + ', ''' + CONVERT(VARCHAR(19), CreatedDate, 120) + ''', ''' + CONVERT(VARCHAR(19), UpdatedDate, 120) + ''');'
FROM EMIS_DB.dbo.Cashiers
WHERE 1=0
ORDER BY Id;

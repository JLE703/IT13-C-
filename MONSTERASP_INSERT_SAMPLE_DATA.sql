-- MonsterASP.NET Sample Data Insertion Script
-- Run this script AFTER creating tables with MONSTERASP_CREATE_TABLES.sql
-- This script inserts sample data for testing purposes

-- ============================================
-- INSERT SAMPLE DATA
-- ============================================

-- Insert sample admin user
-- Password: password123 (SHA256 hash)
INSERT INTO Users (Email, PasswordHash, FirstName, LastName, IsActive)
VALUES ('admin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Admin', 'User', 1);

-- Insert sample departments
INSERT INTO Departments (DepartmentName, DepartmentCode, Icon, IsActive)
VALUES 
('IT', 'IT', 'fa-laptop', 1),
('HR', 'HR', 'fa-users', 1),
('Finance', 'FIN', 'fa-money-bill', 1),
('Operations', 'OPS', 'fa-cogs', 1),
('Marketing', 'MKT', 'fa-bullhorn', 1);

-- Insert sample employees
INSERT INTO Employees (EmployeeId, FirstName, LastName, Email, Position, Department, EmploymentType, WorkSchedule, JoiningDate, Salary, IsActive)
VALUES 
('EMP001', 'John', 'Lee', 'johnlee11@gmail.com', 'Employee', 'IT', 'Full-Time', '9-5', CAST(GETDATE() AS DATE), 50000, 1),
('EMP002', 'Jane', 'Smith', 'jane.smith@example.com', 'HR Manager', 'HR', 'Full-Time', '9-5', CAST(GETDATE() AS DATE), 55000, 1),
('EMP003', 'Michael', 'Johnson', 'michael.johnson@example.com', 'Finance Officer', 'Finance', 'Full-Time', '9-5', CAST(GETDATE() AS DATE), 52000, 1),
('EMP004', 'Sarah', 'Williams', 'sarah.williams@example.com', 'Operations Manager', 'Operations', 'Full-Time', '9-5', CAST(GETDATE() AS DATE), 58000, 1),
('EMP005', 'David', 'Brown', 'david.brown@example.com', 'Marketing Specialist', 'Marketing', 'Full-Time', '9-5', CAST(GETDATE() AS DATE), 48000, 1);

-- Insert sample leave balances
INSERT INTO LeaveBalances (EmployeeId, EmployeeName, TotalLeave, UsedLeave, RemainingLeave, Year)
VALUES 
('EMP001', 'John Lee', 15, 0, 15, YEAR(GETDATE())),
('EMP002', 'Jane Smith', 15, 2, 13, YEAR(GETDATE())),
('EMP003', 'Michael Johnson', 15, 1, 14, YEAR(GETDATE())),
('EMP004', 'Sarah Williams', 15, 3, 12, YEAR(GETDATE())),
('EMP005', 'David Brown', 15, 0, 15, YEAR(GETDATE()));

-- Insert sample payroll records
INSERT INTO Payrolls (EmployeeId, EmployeeName, PayrollPeriod, BasicSalary, Allowances, Deductions, Tax, NetSalary, Status, Remarks)
VALUES 
('EMP001', 'John Lee', '2025-12', 50000, 5000, 2000, 5300, 47700, 'Pending', 'December 2025 payroll'),
('EMP002', 'Jane Smith', '2025-12', 55000, 6000, 2200, 5830, 52970, 'Pending', 'December 2025 payroll'),
('EMP003', 'Michael Johnson', '2025-12', 52000, 5500, 2100, 5560, 49840, 'Approved', 'December 2025 payroll'),
('EMP004', 'Sarah Williams', '2025-12', 58000, 6500, 2300, 6180, 56020, 'Pending', 'December 2025 payroll'),
('EMP005', 'David Brown', '2025-12', 48000, 5000, 1900, 5120, 46080, 'Pending', 'December 2025 payroll');

-- Insert sample attendance records
INSERT INTO AttendanceRecords (EmployeeId, EmployeeName, AttendanceDate, TimeIn, TimeOut, Status, LateMinutes, IsVerified, VerifiedDate)
VALUES 
('EMP001', 'John Lee', CAST(GETDATE() AS DATE), '09:00:00', '17:00:00', 'Present', 0, 1, GETUTCDATE()),
('EMP001', 'John Lee', CAST(GETDATE()-1 AS DATE), '09:15:00', '17:00:00', 'Late', 15, 1, GETUTCDATE()),
('EMP002', 'Jane Smith', CAST(GETDATE() AS DATE), '09:00:00', '17:00:00', 'Present', 0, 1, GETUTCDATE()),
('EMP003', 'Michael Johnson', CAST(GETDATE() AS DATE), '09:00:00', '17:00:00', 'Present', 0, 0, NULL),
('EMP004', 'Sarah Williams', CAST(GETDATE() AS DATE), '09:30:00', '17:00:00', 'Late', 30, 0, NULL),
('EMP005', 'David Brown', CAST(GETDATE()-1 AS DATE), NULL, NULL, 'Absent', 0, 0, NULL);

-- Insert sample leave requests
INSERT INTO LeaveRequests (EmployeeId, EmployeeName, LeaveType, StartDate, EndDate, Days, Reason, Status, ApprovedBy, ApprovalDate)
VALUES 
('EMP001', 'John Lee', 'Annual Leave', CAST(GETDATE()+7 AS DATE), CAST(GETDATE()+9 AS DATE), 3, 'Vacation', 'Pending', NULL, NULL),
('EMP002', 'Jane Smith', 'Sick Leave', CAST(GETDATE()+1 AS DATE), CAST(GETDATE()+1 AS DATE), 1, 'Medical appointment', 'Approved', 'Admin User', GETUTCDATE()),
('EMP003', 'Michael Johnson', 'Annual Leave', CAST(GETDATE()+14 AS DATE), CAST(GETDATE()+21 AS DATE), 8, 'Family trip', 'Pending', NULL, NULL);

-- Insert sample budgets
INSERT INTO Budgets (DepartmentName, AllocatedAmount, SpentAmount, FiscalYear, Status, Notes)
VALUES 
('IT', 500000, 250000, '2025', 'Active', 'IT Department Budget'),
('HR', 300000, 150000, '2025', 'Active', 'HR Department Budget'),
('Finance', 400000, 200000, '2025', 'Active', 'Finance Department Budget'),
('Operations', 600000, 300000, '2025', 'Active', 'Operations Department Budget'),
('Marketing', 350000, 175000, '2025', 'Active', 'Marketing Department Budget');

-- Insert sample transactions
INSERT INTO Transactions (TransactionDate, TransactionType, Category, Amount, FromAccount, ToAccount, ReferenceNumber, Status, Description)
VALUES 
(CAST(GETDATE() AS DATE), 'Expense', 'Office Supplies', 5000, 'Main Account', 'Supplies', 'TXN001', 'Completed', 'Office supplies purchase'),
(CAST(GETDATE()-1 AS DATE), 'Income', 'Sales', 50000, 'Customer Account', 'Main Account', 'TXN002', 'Completed', 'Sales revenue'),
(CAST(GETDATE()-2 AS DATE), 'Transfer', 'Internal Transfer', 25000, 'Main Account', 'Payroll Account', 'TXN003', 'Completed', 'Payroll transfer'),
(CAST(GETDATE()-3 AS DATE), 'Expense', 'Utilities', 8000, 'Main Account', 'Utilities', 'TXN004', 'Completed', 'Electricity and water'),
(CAST(GETDATE()-4 AS DATE), 'Expense', 'Maintenance', 12000, 'Main Account', 'Maintenance', 'TXN005', 'Completed', 'Building maintenance');

-- Insert sample cashiers
INSERT INTO Cashiers (CashierId, FirstName, LastName, Email, PhoneNumber, Department, Position, FloatAmount, Status, HireDate, IsActive)
VALUES 
('CASH001', 'Robert', 'Garcia', 'robert.garcia@example.com', '09123456789', 'Finance', 'Cashier', 10000, 'Active', CAST(GETDATE() AS DATE), 1),
('CASH002', 'Maria', 'Rodriguez', 'maria.rodriguez@example.com', '09987654321', 'Finance', 'Cashier', 10000, 'Active', CAST(GETDATE() AS DATE), 1);

-- Insert sample cashier transactions
INSERT INTO CashierTransactions (CashierId, CashierName, TransactionDate, TransactionType, Category, Amount, ReferenceNumber, PaymentMethod, Status, ReceiptNumber)
VALUES 
('CASH001', 'Robert Garcia', CAST(GETDATE() AS DATE), 'Cash In', 'Collections', 50000, 'REF001', 'Cash', 'Completed', 'RCP001'),
('CASH001', 'Robert Garcia', CAST(GETDATE() AS DATE), 'Cash Out', 'Disbursement', 25000, 'REF002', 'Cash', 'Completed', 'RCP002'),
('CASH002', 'Maria Rodriguez', CAST(GETDATE()-1 AS DATE), 'Cash In', 'Collections', 75000, 'REF003', 'Cash', 'Completed', 'RCP003');

-- Insert sample cashier reconciliation
INSERT INTO CashierReconciliations (CashierId, CashierName, ReconciliationDate, OpeningBalance, TotalCashIn, TotalCashOut, ExpectedBalance, ActualBalance, Variance, Status, Notes)
VALUES 
('CASH001', 'Robert Garcia', CAST(GETDATE() AS DATE), 10000, 50000, 25000, 35000, 35000, 0, 'Balanced', 'Daily reconciliation'),
('CASH002', 'Maria Rodriguez', CAST(GETDATE()-1 AS DATE), 10000, 75000, 30000, 55000, 55000, 0, 'Balanced', 'Daily reconciliation');

-- ============================================
-- SAMPLE DATA INSERTED SUCCESSFULLY
-- ============================================
-- All sample data has been inserted
-- You can now login with:
-- Email: admin@example.com
-- Password: password123

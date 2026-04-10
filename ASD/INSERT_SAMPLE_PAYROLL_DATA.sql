-- Insert sample payroll records for testing
-- Run this script in SQL Server Management Studio against EMIS_DB

-- First, check what employees exist
SELECT * FROM Employees;

-- Insert sample payroll records
-- Update the EmployeeId values to match your actual employees from the Employees table

INSERT INTO Payrolls (EmployeeId, EmployeeName, PayrollPeriod, BasicSalary, Allowances, Deductions, Tax, NetSalary, Status, Remarks, CreatedDate)
VALUES 
-- Sample payroll for first employee
('EMP001', 'John Doe', '2025-11', 50000.00, 5000.00, 2000.00, 5000.00, 48000.00, 'Paid', 'November payroll', GETDATE()),
('EMP001', 'John Doe', '2025-10', 50000.00, 5000.00, 2000.00, 5000.00, 48000.00, 'Paid', 'October payroll', GETDATE()),
('EMP001', 'John Doe', '2025-09', 50000.00, 5000.00, 2000.00, 5000.00, 48000.00, 'Approved', 'September payroll', GETDATE()),

-- Sample payroll for second employee
('EMP002', 'Jane Smith', '2025-11', 60000.00, 7000.00, 2500.00, 6000.00, 58500.00, 'Paid', 'November payroll', GETDATE()),
('EMP002', 'Jane Smith', '2025-10', 60000.00, 7000.00, 2500.00, 6000.00, 58500.00, 'Approved', 'October payroll', GETDATE()),
('EMP002', 'Jane Smith', '2025-09', 60000.00, 7000.00, 2500.00, 6000.00, 58500.00, 'Pending', 'September payroll', GETDATE()),

-- Sample payroll for third employee
('EMP003', 'Michael Johnson', '2025-11', 55000.00, 6000.00, 2200.00, 5500.00, 53300.00, 'Paid', 'November payroll', GETDATE()),
('EMP003', 'Michael Johnson', '2025-10', 55000.00, 6000.00, 2200.00, 5500.00, 53300.00, 'Approved', 'October payroll', GETDATE());

-- Verify the data was inserted
SELECT * FROM Payrolls ORDER BY PayrollPeriod DESC, EmployeeId;

-- Count total records
SELECT COUNT(*) as TotalPayrollRecords FROM Payrolls;

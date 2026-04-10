-- Insert sample payroll records for testing
-- This script inserts payroll data directly without checking Employees table

-- First, verify Payrolls table exists
IF OBJECT_ID('Payrolls', 'U') IS NULL
BEGIN
    PRINT 'Error: Payrolls table does not exist'
END
ELSE
BEGIN
    PRINT 'Payrolls table found. Inserting sample data...'
    
    -- Insert sample payroll records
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
    
    PRINT 'Sample payroll data inserted successfully!'
END

-- Verify the data was inserted
SELECT 'Total Payroll Records:' as Message, COUNT(*) as Count FROM Payrolls;

-- Display the inserted records
SELECT * FROM Payrolls ORDER BY PayrollPeriod DESC, EmployeeId;

-- Complete Payroll Setup Script
-- Run this in SQL Server Management Studio against EMIS_DB

-- Step 1: Create Payrolls table if it doesn't exist
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Payrolls')
BEGIN
    CREATE TABLE Payrolls (
        Id INT PRIMARY KEY IDENTITY(1,1),
        EmployeeId NVARCHAR(MAX) NOT NULL,
        EmployeeName NVARCHAR(MAX) NOT NULL,
        PayrollPeriod NVARCHAR(MAX) NOT NULL,
        BasicSalary DECIMAL(18, 2) NOT NULL,
        Allowances DECIMAL(18, 2) NOT NULL,
        Deductions DECIMAL(18, 2) NOT NULL,
        Tax DECIMAL(18, 2) NOT NULL,
        NetSalary DECIMAL(18, 2) NOT NULL,
        Status NVARCHAR(MAX) NOT NULL DEFAULT 'Pending',
        Remarks NVARCHAR(MAX),
        CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),
        UpdatedDate DATETIME2
    );
    
    PRINT 'Payrolls table created successfully!';
END
ELSE
BEGIN
    PRINT 'Payrolls table already exists.';
END

-- Step 2: Clear existing data (optional - comment out if you want to keep existing data)
-- DELETE FROM Payrolls;

-- Step 3: Insert sample payroll records
INSERT INTO Payrolls (EmployeeId, EmployeeName, PayrollPeriod, BasicSalary, Allowances, Deductions, Tax, NetSalary, Status, Remarks, CreatedDate)
VALUES 
('EMP001', 'John Doe', '2025-11', 50000.00, 5000.00, 2000.00, 5000.00, 48000.00, 'Paid', 'November payroll', GETDATE()),
('EMP001', 'John Doe', '2025-10', 50000.00, 5000.00, 2000.00, 5000.00, 48000.00, 'Paid', 'October payroll', GETDATE()),
('EMP001', 'John Doe', '2025-09', 50000.00, 5000.00, 2000.00, 5000.00, 48000.00, 'Approved', 'September payroll', GETDATE()),
('EMP002', 'Jane Smith', '2025-11', 60000.00, 7000.00, 2500.00, 6000.00, 58500.00, 'Paid', 'November payroll', GETDATE()),
('EMP002', 'Jane Smith', '2025-10', 60000.00, 7000.00, 2500.00, 6000.00, 58500.00, 'Approved', 'October payroll', GETDATE()),
('EMP002', 'Jane Smith', '2025-09', 60000.00, 7000.00, 2500.00, 6000.00, 58500.00, 'Pending', 'September payroll', GETDATE()),
('EMP003', 'Michael Johnson', '2025-11', 55000.00, 6000.00, 2200.00, 5500.00, 53300.00, 'Paid', 'November payroll', GETDATE()),
('EMP003', 'Michael Johnson', '2025-10', 55000.00, 6000.00, 2200.00, 5500.00, 53300.00, 'Approved', 'October payroll', GETDATE());

PRINT 'Sample payroll data inserted successfully!';

-- Step 4: Verify the data
PRINT '';
PRINT 'Total Payroll Records:';
SELECT COUNT(*) as TotalRecords FROM Payrolls;

PRINT '';
PRINT 'All Payroll Records:';
SELECT * FROM Payrolls ORDER BY PayrollPeriod DESC, EmployeeId;

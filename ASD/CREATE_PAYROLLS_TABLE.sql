-- Create Payrolls table if it doesn't exist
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

-- Verify table was created
SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Payrolls';

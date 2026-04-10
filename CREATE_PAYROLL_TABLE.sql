-- Create Payroll table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Payrolls')
BEGIN
    CREATE TABLE [Payrolls] (
        [Id] int NOT NULL IDENTITY(1,1),
        [EmployeeId] nvarchar(max) NOT NULL,
        [EmployeeName] nvarchar(max) NOT NULL,
        [PayrollPeriod] nvarchar(max) NOT NULL,
        [BasicSalary] decimal(18,2) NOT NULL,
        [Allowances] decimal(18,2) NOT NULL,
        [Deductions] decimal(18,2) NOT NULL,
        [Tax] decimal(18,2) NOT NULL,
        [NetSalary] decimal(18,2) NOT NULL,
        [Status] nvarchar(max) NOT NULL,
        [Remarks] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        CONSTRAINT [PK_Payrolls] PRIMARY KEY ([Id])
    );
    
    PRINT 'Payroll table created successfully!';
END
ELSE
BEGIN
    PRINT 'Payroll table already exists!';
END

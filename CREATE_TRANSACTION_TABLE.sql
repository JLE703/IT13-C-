-- Create Transaction table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Transactions')
BEGIN
    CREATE TABLE [Transactions] (
        [Id] int NOT NULL IDENTITY(1,1),
        [TransactionDate] datetime2 NOT NULL,
        [TransactionType] nvarchar(max) NOT NULL,
        [Category] nvarchar(max) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [FromAccount] nvarchar(max) NOT NULL,
        [ToAccount] nvarchar(max) NOT NULL,
        [ReferenceNumber] nvarchar(max) NOT NULL,
        [Status] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        CONSTRAINT [PK_Transactions] PRIMARY KEY ([Id])
    );
    
    PRINT 'Transaction table created successfully!';
    
    -- Insert sample data
    INSERT INTO [Transactions] ([TransactionDate], [TransactionType], [Category], [Amount], [FromAccount], [ToAccount], [ReferenceNumber], [Status], [Description], [CreatedDate])
    VALUES 
        (DATEADD(DAY, -10, GETDATE()), 'Expense', 'Payroll', 45000, 'Main Account', 'Payroll Account', 'PAY-001', 'Completed', 'Salary Payment - November', GETDATE()),
        (DATEADD(DAY, -8, GETDATE()), 'Expense', 'Operations', 2500, 'Main Account', 'Supplies', 'SUP-001', 'Completed', 'Office Supplies Purchase', GETDATE()),
        (DATEADD(DAY, -6, GETDATE()), 'Income', 'Sales', 15000, 'Client Account', 'Main Account', 'INV-001', 'Completed', 'Client Invoice Payment', GETDATE()),
        (DATEADD(DAY, -4, GETDATE()), 'Expense', 'Maintenance', 3200, 'Main Account', 'Vendor Account', 'MNT-001', 'Pending', 'Equipment Maintenance', GETDATE()),
        (DATEADD(DAY, -2, GETDATE()), 'Expense', 'Utilities', 1800, 'Main Account', 'Utilities', 'UTL-001', 'Completed', 'Utility Bills Payment', GETDATE());
    
    PRINT 'Sample transaction records inserted!';
END
ELSE
BEGIN
    PRINT 'Transaction table already exists!';
END

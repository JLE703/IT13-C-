-- Create Budget table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Budgets')
BEGIN
    CREATE TABLE [Budgets] (
        [Id] int NOT NULL IDENTITY(1,1),
        [DepartmentName] nvarchar(max) NOT NULL,
        [AllocatedAmount] decimal(18,2) NOT NULL,
        [SpentAmount] decimal(18,2) NOT NULL,
        [FiscalYear] nvarchar(max) NOT NULL,
        [Status] nvarchar(max) NOT NULL,
        [Notes] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        CONSTRAINT [PK_Budgets] PRIMARY KEY ([Id])
    );
    
    PRINT 'Budget table created successfully!';
    
    -- Insert sample data
    INSERT INTO [Budgets] ([DepartmentName], [AllocatedAmount], [SpentAmount], [FiscalYear], [Status], [CreatedDate])
    VALUES 
        ('IT Department', 100000, 75000, '2025', 'Active', GETDATE()),
        ('HR Department', 50000, 35000, '2025', 'Active', GETDATE()),
        ('Finance Department', 80000, 60000, '2025', 'Active', GETDATE()),
        ('Marketing Department', 70000, 55000, '2025', 'Active', GETDATE());
    
    PRINT 'Sample budget records inserted!';
END
ELSE
BEGIN
    PRINT 'Budget table already exists!';
END

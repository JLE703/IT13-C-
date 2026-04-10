-- Create Cashiers Table
CREATE TABLE [Cashiers] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [CashierId] NVARCHAR(50) NOT NULL UNIQUE,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [Email] NVARCHAR(100) NOT NULL UNIQUE,
    [PhoneNumber] NVARCHAR(20) NOT NULL,
    [Department] NVARCHAR(100) NOT NULL,
    [Position] NVARCHAR(100) NOT NULL,
    [FloatAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'Active',
    [HireDate] DATETIME2 NOT NULL,
    [Remarks] NVARCHAR(500),
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedDate] DATETIME2 NOT NULL DEFAULT GETDATE(),
    [UpdatedDate] DATETIME2
);

-- Create indexes for Cashiers
CREATE UNIQUE INDEX [IX_Cashiers_Email] ON [Cashiers]([Email]);
CREATE UNIQUE INDEX [IX_Cashiers_CashierId] ON [Cashiers]([CashierId]);

-- Create CashierTransactions Table
CREATE TABLE [CashierTransactions] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [CashierId] INT NOT NULL,
    [CashierName] NVARCHAR(200) NOT NULL,
    [TransactionDate] DATETIME2 NOT NULL,
    [TransactionType] NVARCHAR(50) NOT NULL,
    [Category] NVARCHAR(100) NOT NULL,
    [Amount] DECIMAL(18,2) NOT NULL,
    [ReferenceNumber] NVARCHAR(100) NOT NULL,
    [PaymentMethod] NVARCHAR(50) NOT NULL DEFAULT 'Cash',
    [Description] NVARCHAR(500),
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'Completed',
    [ReceiptNumber] NVARCHAR(100),
    [CreatedDate] DATETIME2 NOT NULL DEFAULT GETDATE(),
    [UpdatedDate] DATETIME2
);

-- Create indexes for CashierTransactions
CREATE INDEX [IX_CashierTransactions_CashierId] ON [CashierTransactions]([CashierId]);
CREATE INDEX [IX_CashierTransactions_TransactionDate] ON [CashierTransactions]([TransactionDate]);

-- Create CashierReconciliations Table
CREATE TABLE [CashierReconciliations] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [CashierId] INT NOT NULL,
    [CashierName] NVARCHAR(200) NOT NULL,
    [ReconciliationDate] DATETIME2 NOT NULL,
    [OpeningBalance] DECIMAL(18,2) NOT NULL,
    [TotalCashIn] DECIMAL(18,2) NOT NULL,
    [TotalCashOut] DECIMAL(18,2) NOT NULL,
    [ExpectedBalance] DECIMAL(18,2) NOT NULL,
    [ActualBalance] DECIMAL(18,2) NOT NULL,
    [Variance] DECIMAL(18,2) NOT NULL,
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'Pending',
    [Notes] NVARCHAR(500),
    [CreatedDate] DATETIME2 NOT NULL DEFAULT GETDATE(),
    [UpdatedDate] DATETIME2
);

-- Create indexes for CashierReconciliations
CREATE INDEX [IX_CashierReconciliations_CashierId] ON [CashierReconciliations]([CashierId]);
CREATE INDEX [IX_CashierReconciliations_ReconciliationDate] ON [CashierReconciliations]([ReconciliationDate]);

-- Insert sample cashier data (optional)
INSERT INTO [Cashiers] (
    [CashierId], [FirstName], [LastName], [Email], [PhoneNumber], 
    [Department], [Position], [FloatAmount], [Status], [HireDate], [IsActive]
) VALUES
(
    'CSH001', 'Maria', 'Santos', 'maria.santos@example.com', '+63 9171234567',
    'Finance', 'Senior Cashier', 5000.00, 'Active', GETDATE(), 1
),
(
    'CSH002', 'Juan', 'Dela Cruz', 'juan.delacruz@example.com', '+63 9171234568',
    'Finance', 'Cashier', 3000.00, 'Active', GETDATE(), 1
),
(
    'CSH003', 'Rosa', 'Garcia', 'rosa.garcia@example.com', '+63 9171234569',
    'Accounting', 'Cashier', 3000.00, 'Active', GETDATE(), 1
);

-- Verify tables were created
SELECT 'Cashiers' AS TableName, COUNT(*) AS RecordCount FROM [Cashiers]
UNION ALL
SELECT 'CashierTransactions' AS TableName, COUNT(*) AS RecordCount FROM [CashierTransactions]
UNION ALL
SELECT 'CashierReconciliations' AS TableName, COUNT(*) AS RecordCount FROM [CashierReconciliations];

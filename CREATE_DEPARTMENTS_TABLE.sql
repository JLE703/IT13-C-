-- Create Departments table
USE EMIS_DB;

-- Check if table exists
IF OBJECT_ID('dbo.Departments', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Departments] (
        [Id] INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
        [Name] NVARCHAR(MAX) NOT NULL,
        [Description] NVARCHAR(MAX) NOT NULL,
        [Icon] NVARCHAR(MAX) NOT NULL,
        [IsActive] BIT NOT NULL DEFAULT 1,
        [CreatedDate] DATETIME2 NOT NULL DEFAULT GETDATE(),
        [UpdatedDate] DATETIME2 NULL
    );
    
    PRINT 'Departments table created successfully';
END
ELSE
BEGIN
    PRINT 'Departments table already exists';
END

-- Insert sample departments
INSERT INTO [dbo].[Departments] ([Name], [Description], [Icon], [IsActive], [CreatedDate])
VALUES 
('IT', 'Information Technology', 'fas fa-laptop text-primary', 1, GETDATE()),
('HR', 'Human Resources', 'fas fa-users text-success', 1, GETDATE()),
('Finance', 'Finance Department', 'fas fa-money-bill-wave text-warning', 1, GETDATE()),
('Marketing', 'Marketing Department', 'fas fa-bullhorn text-info', 1, GETDATE()),
('Operations', 'Operations Department', 'fas fa-cogs text-secondary', 1, GETDATE());

PRINT 'Sample departments inserted successfully';

-- Verify data
SELECT * FROM [dbo].[Departments];

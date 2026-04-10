-- Add Positions column to Departments table
-- This allows departments to define their available positions

USE EMIS_DB;
GO

-- Check if column already exists before adding
IF NOT EXISTS (SELECT * FROM sys.columns 
               WHERE object_id = OBJECT_ID(N'[dbo].[Departments]') 
               AND name = 'Positions')
BEGIN
    ALTER TABLE Departments
    ADD Positions NVARCHAR(MAX) NULL;
    
    PRINT 'Positions column added successfully';
END
ELSE
BEGIN
    PRINT 'Positions column already exists';
END
GO

-- Update existing departments with default positions
UPDATE Departments SET Positions = 'Software Developer, Senior Developer, DevOps Engineer, IT Manager, System Administrator' WHERE Name = 'IT' AND Positions IS NULL;
UPDATE Departments SET Positions = 'HR Manager, Recruiter, HR Specialist, Payroll Officer' WHERE Name = 'Human Resources' AND Positions IS NULL;
UPDATE Departments SET Positions = 'Accountant, Finance Manager, Auditor, Financial Analyst' WHERE Name = 'Finance' AND Positions IS NULL;
UPDATE Departments SET Positions = 'Marketing Manager, Content Writer, Social Media Manager, Marketing Analyst' WHERE Name = 'Marketing' AND Positions IS NULL;
UPDATE Departments SET Positions = 'Operations Manager, Logistics Coordinator, Process Analyst, Operations Specialist' WHERE Name = 'Operations' AND Positions IS NULL;

PRINT 'Default positions added to existing departments';
GO

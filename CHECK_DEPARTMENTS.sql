-- Check if departments exist in database
USE EMIS_DB;
GO

-- Check if Departments table exists
IF OBJECT_ID('Departments', 'U') IS NOT NULL
BEGIN
    PRINT 'Departments table exists';
    
    -- Check if Positions column exists
    IF EXISTS (SELECT * FROM sys.columns 
               WHERE object_id = OBJECT_ID(N'[dbo].[Departments]') 
               AND name = 'Positions')
    BEGIN
        PRINT 'Positions column exists';
    END
    ELSE
    BEGIN
        PRINT 'WARNING: Positions column does NOT exist - this will cause loading errors!';
    END
    
    -- Show all departments
    SELECT * FROM Departments;
    
    -- Show count
    SELECT COUNT(*) AS TotalDepartments FROM Departments;
END
ELSE
BEGIN
    PRINT 'ERROR: Departments table does not exist!';
END
GO

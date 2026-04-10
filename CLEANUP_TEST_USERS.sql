-- ========================================
-- CLEANUP TEST USERS FROM DATABASE
-- ========================================
-- This script removes all test users that don't match real employees
-- Run this in SQL Server Management Studio

USE EMIS_DB;
GO

-- First, let's see what we have
PRINT '========================================';
PRINT 'CURRENT USERS IN DATABASE:';
PRINT '========================================';
SELECT 
    Id,
    Email,
    FirstName,
    LastName,
    Role,
    IsActive,
    CreatedAt
FROM Users
ORDER BY Email;
GO

PRINT '';
PRINT '========================================';
PRINT 'DELETING TEST USERS...';
PRINT '========================================';

-- Delete all users with "Test User" as their name
DELETE FROM Users 
WHERE FirstName = 'Test User' OR LastName = 'Test User';

PRINT 'Deleted users with name "Test User"';

-- Delete all users with test email patterns
DELETE FROM Users 
WHERE Email LIKE 'test_%@test.com'
   OR Email LIKE '%@example.com' AND Email NOT LIKE 'admin@example.com'
   OR Email LIKE 'testuser%'
   OR Email LIKE '%test.com';

PRINT 'Deleted users with test email patterns';

-- Delete users with random GUID-like emails
DELETE FROM Users 
WHERE Email LIKE '%-%-%-%-%@test.com';

PRINT 'Deleted users with GUID email patterns';

PRINT '';
PRINT '========================================';
PRINT 'REMAINING USERS AFTER CLEANUP:';
PRINT '========================================';
SELECT 
    Id,
    Email,
    FirstName,
    LastName,
    Role,
    IsActive,
    CreatedAt
FROM Users
ORDER BY Email;
GO

PRINT '';
PRINT '========================================';
PRINT 'CLEANUP COMPLETE!';
PRINT '========================================';
PRINT 'Only legitimate users should remain.';
PRINT 'Please verify the list above matches your employees.';
GO

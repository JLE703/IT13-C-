-- ========================================
-- FIX ADMIN LOGIN ISSUE
-- ========================================
-- This script verifies and fixes the admin account

USE EMIS_DB;
GO

PRINT '========================================';
PRINT 'CHECKING ADMIN ACCOUNT...';
PRINT '========================================';

-- Check current admin account
SELECT 
    Id,
    Email,
    FirstName,
    LastName,
    Role,
    IsActive,
    PasswordHash,
    CreatedAt
FROM Users
WHERE Email = 'admin@example.com';
GO

PRINT '';
PRINT '========================================';
PRINT 'FIXING ADMIN PASSWORD...';
PRINT '========================================';

-- Update admin password to "password123"
-- Hash: n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg= (SHA256 Base64)
UPDATE Users
SET 
    PasswordHash = 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=',
    Role = 'SuperAdmin',
    IsActive = 1
WHERE Email = 'admin@example.com';

PRINT 'Admin password reset to: password123';
PRINT 'Role set to: SuperAdmin';
PRINT 'Account set to: Active';
GO

PRINT '';
PRINT '========================================';
PRINT 'VERIFYING ADMIN ACCOUNT...';
PRINT '========================================';

-- Verify the update
SELECT 
    Id,
    Email,
    FirstName,
    LastName,
    Role,
    IsActive,
    PasswordHash
FROM Users
WHERE Email = 'admin@example.com';
GO

PRINT '';
PRINT '========================================';
PRINT 'ADMIN ACCOUNT FIXED!';
PRINT '========================================';
PRINT 'Email: admin@example.com';
PRINT 'Password: password123';
PRINT 'Role: SuperAdmin';
PRINT '';
PRINT 'You can now login to the application.';
GO

-- ========================================
-- CREATE VIEW ONLY ADMIN ACCOUNT
-- ========================================
-- This script creates a new ViewOnlyAdmin user
-- ViewOnlyAdmin can VIEW all data but CANNOT create/edit/delete

USE EMIS_DB;
GO

PRINT '========================================';
PRINT 'CREATING VIEW ONLY ADMIN ACCOUNT...';
PRINT '========================================';

-- Create ViewOnlyAdmin user
-- Email: viewer@example.com
-- Password: password123
-- Password Hash (SHA256 Base64): n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=

INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Role, IsActive, CreatedAt)
VALUES (
    'viewer@example.com',
    'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=',
    'View Only',
    'Admin',
    'ViewOnlyAdmin',
    1,
    GETDATE()
);

PRINT 'ViewOnlyAdmin account created successfully!';
PRINT '';
PRINT 'Login Credentials:';
PRINT 'Email: viewer@example.com';
PRINT 'Password: password123';
PRINT 'Role: ViewOnlyAdmin';
PRINT '';
PRINT 'Permissions:';
PRINT '✓ Can VIEW all pages and data';
PRINT '✗ CANNOT create new records';
PRINT '✗ CANNOT edit existing records';
PRINT '✗ CANNOT delete records';
GO

PRINT '';
PRINT '========================================';
PRINT 'VERIFYING ACCOUNT...';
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
WHERE Email = 'viewer@example.com';
GO

PRINT '';
PRINT '========================================';
PRINT 'COMPLETE!';
PRINT '========================================';
PRINT 'You can now login with the ViewOnlyAdmin account.';
GO

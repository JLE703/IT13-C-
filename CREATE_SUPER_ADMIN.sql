-- Create Super Admin User
-- Email: superadmin@example.com
-- Password: password123
-- Role: SuperAdmin

-- First, check if user already exists
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'superadmin@example.com')
BEGIN
    INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Role, IsActive, CreatedAt)
    VALUES (
        'superadmin@example.com',
        'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=',
        'Super',
        'Admin',
        'SuperAdmin',
        1,
        GETDATE()
    );
    PRINT 'Super Admin user created successfully!';
END
ELSE
BEGIN
    -- Update existing user to SuperAdmin role
    UPDATE Users 
    SET Role = 'SuperAdmin'
    WHERE Email = 'superadmin@example.com';
    PRINT 'Existing user updated to SuperAdmin role!';
END

-- Verify the user was created
SELECT Id, Email, FirstName, LastName, Role, IsActive, CreatedAt 
FROM Users 
WHERE Email = 'superadmin@example.com';

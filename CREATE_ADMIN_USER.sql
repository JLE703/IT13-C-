-- Create admin account if it doesn't exist
-- Email: admin@example.com
-- Password: admin123
-- SHA256 Hash of "admin123": 0192023a7bbd73250516f069df18b500

IF NOT EXISTS (SELECT * FROM Users WHERE Email = 'admin@example.com')
BEGIN
    INSERT INTO Users (Email, PasswordHash, FirstName, LastName, IsActive, CreatedAt)
    VALUES (
        'admin@example.com',
        '0192023a7bbd73250516f069df18b500',
        'Admin',
        'User',
        1,
        GETUTCDATE()
    );
    
    PRINT 'Admin account created successfully!';
    PRINT 'Email: admin@example.com';
    PRINT 'Password: admin123';
END
ELSE
BEGIN
    PRINT 'Admin account already exists!';
END

-- Verify the account was created
SELECT * FROM Users WHERE Email = 'admin@example.com';

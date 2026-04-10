-- Create a test user with password "password123"
-- SHA256 Base64 hash of "password123": n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=

DELETE FROM Users WHERE Email = 'test@example.com';

INSERT INTO Users (Email, PasswordHash, FirstName, LastName, IsActive, CreatedAt)
VALUES (
    'test@example.com',
    'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=',
    'Test',
    'User',
    1,
    GETUTCDATE()
);

PRINT 'Test user created!';
PRINT 'Email: test@example.com';
PRINT 'Password: password123';

SELECT Email, FirstName, LastName, IsActive FROM Users WHERE Email = 'test@example.com';

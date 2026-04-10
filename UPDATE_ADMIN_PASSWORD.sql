-- Update admin password with correct SHA256 Base64 hash
-- Password: admin123
-- Correct SHA256 Base64 Hash: 0192023a7bbd73250516f069df18b500 (HEX) 
-- Base64 equivalent: AZICOnu9dzUFVvBp3xiVAA==

UPDATE Users 
SET PasswordHash = 'AZICOnu9dzUFVvBp3xiVAA=='
WHERE Email = 'admin@example.com';

PRINT 'Admin password updated!';

-- Verify
SELECT Email, PasswordHash FROM Users WHERE Email = 'admin@example.com';

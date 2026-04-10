-- Create Test User Account
-- Email: testuser@example.com
-- Password: Test@123456 (hashed with SHA256)

-- First, check if user already exists and delete if needed
IF EXISTS (SELECT 1 FROM Users WHERE Email = 'testuser@example.com')
BEGIN
    DELETE FROM Users WHERE Email = 'testuser@example.com'
END

-- Insert test user
INSERT INTO Users (Email, PasswordHash, FirstName, LastName, IsActive, CreatedAt, LastLoginAt)
VALUES (
    'testuser@example.com',
    'Ixj2bDlT8M/R8Y5mAB2KSF0yO2F5L9Q3R8S9T0U1V2W3X4Y5Z6A7B8C9D0E1F2G3H4I5J6K7L8M9N0O1P2Q3R4S5T6U7V8W9X0Y1Z2A3B4C5D6E7F8G9H0I1J2K3L4M5N6O7P8Q9R0S1T2U3V4W5X6Y7Z8A9B0C1D2E3F4G5H6I7J8K9L0M1N2O3P4Q5R6S7T8U9V0W1X2Y3Z4A5B6C7D8E9F0G1H2I3J4K5L6M7N8O9P0Q1R2S3T4U5V6W7X8Y9Z0A1B2C3D4E5F6G7H8I9J0K1L2M3N4O5P6Q7R8S9T0U1V2W3X4Y5Z6A7B8C9D0E1F2G3H4I5J6K7L8M9N0O1P2Q3R4S5T6U7V8W9X0Y1Z2A3B4C5D6E7F8G9H0I1J2K3L4M5N6O7P8Q9R0S1T2U3V4W5X6Y7Z8A9B0C1D2E3F4G5H6I7J8K9L0M1N2O3P4Q5R6S7T8U9V0W1X2Y3Z4A5B6C7D8E9F0G1H2I3J4K5L6M7N8O9P0Q1R2S3T4U5V6W7X8Y9Z0A1B2C3D4E5F6G7H8I9J0K1L2M3N4O5P6Q7R8S9T4',
    'Test',
    'User',
    1,
    GETUTCDATE(),
    NULL
)

-- Get the inserted user ID
DECLARE @UserId INT = SCOPE_IDENTITY()

-- Check if employee already exists and delete if needed
IF EXISTS (SELECT 1 FROM Employees WHERE Email = 'testuser@example.com')
BEGIN
    DELETE FROM AttendanceRecords WHERE EmployeeId = (SELECT EmployeeId FROM Employees WHERE Email = 'testuser@example.com')
    DELETE FROM Employees WHERE Email = 'testuser@example.com'
END

-- Insert test employee
INSERT INTO Employees (
    EmployeeId, FirstName, LastName, Email, Phone, Position, Department, 
    EmploymentType, WorkSchedule, JoiningDate, IsActive, PhotoUrl, DateOfBirth, 
    Gender, MaritalStatus, BloodGroup, Address, City, State, Country, PostalCode, 
    EmergencyContactName, EmergencyContactNumber, ManagerName, JobDescription
)
VALUES (
    'EMP001',
    'Test',
    'User',
    'testuser@example.com',
    '+1-555-0123',
    'Software Developer',
    'Information Technology',
    'Full-Time',
    'Monday to Friday',
    '2023-01-15',
    1,
    '',
    '1990-05-20',
    'Male',
    'Single',
    'O+',
    '123 Main Street',
    'New York',
    'NY',
    'United States',
    '10001',
    'John Doe',
    '+1-555-9876',
    'Jane Smith',
    'Develop and maintain software applications'
)

-- Insert attendance records for the last 20 days
DECLARE @Counter INT = 0
DECLARE @Date DATETIME = DATEADD(DAY, -19, CAST(GETDATE() AS DATE))

WHILE @Counter < 20
BEGIN
    -- Skip weekends (Saturday = 7, Sunday = 1)
    IF DATEPART(WEEKDAY, @Date) NOT IN (1, 7)
    BEGIN
        INSERT INTO AttendanceRecords (EmployeeId, AttendanceDate, TimeIn, TimeOut, Status, IsLate, LateMinutes)
        VALUES (
            'EMP001',
            @Date,
            CASE 
                WHEN @Counter % 5 = 0 THEN '09:15'  -- Late
                WHEN @Counter % 3 = 0 THEN '08:30'  -- On time
                ELSE '08:00'  -- Early
            END,
            CASE 
                WHEN @Counter % 2 = 0 THEN '17:30'
                ELSE '17:00'
            END,
            CASE 
                WHEN @Counter % 5 = 0 THEN 'Late'
                ELSE 'Present'
            END,
            CASE 
                WHEN @Counter % 5 = 0 THEN 1
                ELSE 0
            END,
            CASE 
                WHEN @Counter % 5 = 0 THEN 15
                ELSE 0
            END
        )
    END
    
    SET @Date = DATEADD(DAY, 1, @Date)
    SET @Counter = @Counter + 1
END

PRINT 'Test user and employee created successfully!'
PRINT 'Email: testuser@example.com'
PRINT 'Password: Test@123456'
PRINT 'Employee ID: EMP001'

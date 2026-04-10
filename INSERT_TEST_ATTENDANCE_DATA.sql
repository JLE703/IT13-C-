-- INSERT TEST ATTENDANCE DATA FOR CHARTS
USE EMIS_DB;
GO

-- First, check if we have employees
DECLARE @EmployeeCount INT;
SELECT @EmployeeCount = COUNT(*) FROM Employees;
PRINT 'Total Employees: ' + CAST(@EmployeeCount AS VARCHAR(10));

-- If no employees, create some test employees
IF @EmployeeCount = 0
BEGIN
    PRINT 'Creating test employees...';
    INSERT INTO Employees (EmployeeId, FirstName, LastName, Email, Position, Department, EmploymentType, WorkSchedule, JoiningDate, IsActive, CreatedDate)
    VALUES 
        ('EMP001', 'John', 'Lee', 'john@example.com', 'Developer', 'IT', 'Full-Time', '9-5', GETDATE(), 1, GETDATE()),
        ('EMP002', 'Jane', 'Smith', 'jane@example.com', 'Manager', 'HR', 'Full-Time', '9-5', GETDATE(), 1, GETDATE()),
        ('EMP003', 'Mike', 'Johnson', 'mike@example.com', 'Analyst', 'Finance', 'Full-Time', '9-5', GETDATE(), 1, GETDATE()),
        ('EMP004', 'Sarah', 'Williams', 'sarah@example.com', 'Designer', 'IT', 'Full-Time', '9-5', GETDATE(), 1, GETDATE()),
        ('EMP005', 'Tom', 'Brown', 'tom@example.com', 'Executive', 'Marketing', 'Full-Time', '9-5', GETDATE(), 1, GETDATE());
    PRINT 'Test employees created';
END

-- Clear existing attendance records
DELETE FROM AttendanceRecords;
PRINT 'Cleared existing attendance records';

-- Insert test attendance data for the last 7 days
DECLARE @StartDate DATE = DATEADD(DAY, -6, CAST(GETDATE() AS DATE));
DECLARE @EndDate DATE = CAST(GETDATE() AS DATE);
DECLARE @CurrentDate DATE = @StartDate;
DECLARE @EmployeeId NVARCHAR(50);
DECLARE @Counter INT = 0;

PRINT 'Inserting attendance records from ' + CAST(@StartDate AS VARCHAR(10)) + ' to ' + CAST(@EndDate AS VARCHAR(10));

WHILE @CurrentDate <= @EndDate
BEGIN
    -- Insert records for each employee
    INSERT INTO AttendanceRecords (EmployeeId, AttendanceDate, TimeIn, TimeOut, Status, IsLate, LateMinutes, CreatedDate)
    SELECT 
        EmployeeId,
        @CurrentDate,
        DATEADD(HOUR, 9, @CurrentDate),
        DATEADD(HOUR, 17, @CurrentDate),
        CASE 
            WHEN ROW_NUMBER() OVER (ORDER BY EmployeeId) % 5 = 0 THEN 'Absent'
            WHEN ROW_NUMBER() OVER (ORDER BY EmployeeId) % 4 = 0 THEN 'Late'
            ELSE 'Present'
        END,
        CASE 
            WHEN ROW_NUMBER() OVER (ORDER BY EmployeeId) % 4 = 0 THEN 1
            ELSE 0
        END,
        CASE 
            WHEN ROW_NUMBER() OVER (ORDER BY EmployeeId) % 4 = 0 THEN 15
            ELSE 0
        END,
        GETDATE()
    FROM Employees
    WHERE IsActive = 1;
    
    SET @CurrentDate = DATEADD(DAY, 1, @CurrentDate);
    SET @Counter = @Counter + 1;
END

-- Verify data was inserted
DECLARE @TotalRecords INT;
SELECT @TotalRecords = COUNT(*) FROM AttendanceRecords;
PRINT 'Total attendance records inserted: ' + CAST(@TotalRecords AS VARCHAR(10));

-- Show sample data
PRINT 'Sample attendance records:';
SELECT TOP 10 
    AttendanceId,
    EmployeeId,
    AttendanceDate,
    Status,
    IsLate,
    LateMinutes
FROM AttendanceRecords
ORDER BY AttendanceDate DESC, EmployeeId;

-- Show data by date
PRINT 'Records by date:';
SELECT 
    CAST(AttendanceDate AS DATE) as Date,
    COUNT(*) as RecordCount,
    SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END) as PresentCount,
    SUM(CASE WHEN Status = 'Late' THEN 1 ELSE 0 END) as LateCount,
    SUM(CASE WHEN Status = 'Absent' THEN 1 ELSE 0 END) as AbsentCount
FROM AttendanceRecords
GROUP BY CAST(AttendanceDate AS DATE)
ORDER BY Date DESC;

GO

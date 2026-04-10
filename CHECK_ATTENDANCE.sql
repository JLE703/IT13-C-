-- Check Attendance Records
USE EMIS_DB;
GO

-- Check if AttendanceRecords table exists
IF OBJECT_ID('AttendanceRecords', 'U') IS NOT NULL
BEGIN
    PRINT 'AttendanceRecords table exists';
    
    -- Count total records
    SELECT COUNT(*) as TotalRecords FROM AttendanceRecords;
    
    -- Show all records
    SELECT 
        AttendanceId,
        EmployeeId,
        AttendanceDate,
        TimeIn,
        TimeOut,
        Status,
        IsLate,
        LateMinutes,
        CreatedDate
    FROM AttendanceRecords
    ORDER BY CreatedDate DESC;
    
    -- Check records for today
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);
    SELECT 
        AttendanceId,
        EmployeeId,
        AttendanceDate,
        TimeIn,
        TimeOut,
        Status
    FROM AttendanceRecords
    WHERE AttendanceDate = @Today;
END
ELSE
BEGIN
    PRINT 'AttendanceRecords table does not exist!';
END
GO

-- Check Employees table
SELECT COUNT(*) as TotalEmployees FROM Employees;
SELECT TOP 5 EmployeeId, FirstName, LastName FROM Employees;
GO

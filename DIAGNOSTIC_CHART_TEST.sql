-- DIAGNOSTIC TEST FOR CHART DATA
USE EMIS_DB;
GO

-- Check 1: Count total attendance records
PRINT '=== ATTENDANCE RECORDS COUNT ===';
SELECT COUNT(*) as TotalAttendanceRecords FROM AttendanceRecords;
GO

-- Check 2: Show all attendance records with dates
PRINT '=== ALL ATTENDANCE RECORDS ===';
SELECT TOP 20
    AttendanceId,
    EmployeeId,
    AttendanceDate,
    Status,
    IsLate,
    CreatedDate
FROM AttendanceRecords
ORDER BY AttendanceDate DESC;
GO

-- Check 3: Count records by date
PRINT '=== RECORDS BY DATE ===';
SELECT 
    CAST(AttendanceDate AS DATE) as Date,
    COUNT(*) as RecordCount
FROM AttendanceRecords
GROUP BY CAST(AttendanceDate AS DATE)
ORDER BY Date DESC;
GO

-- Check 4: Count records by status
PRINT '=== RECORDS BY STATUS ===';
SELECT 
    Status,
    COUNT(*) as Count
FROM AttendanceRecords
GROUP BY Status;
GO

-- Check 5: Count late records
PRINT '=== LATE RECORDS ===';
SELECT 
    COUNT(*) as LateCount
FROM AttendanceRecords
WHERE IsLate = 1;
GO

-- Check 6: Check employees
PRINT '=== EMPLOYEES COUNT ===';
SELECT COUNT(*) as TotalEmployees FROM Employees;
GO

-- Check 7: Check if today has any records
PRINT '=== TODAY''S RECORDS ===';
DECLARE @Today DATE = CAST(GETDATE() AS DATE);
SELECT 
    AttendanceId,
    EmployeeId,
    AttendanceDate,
    Status,
    IsLate
FROM AttendanceRecords
WHERE AttendanceDate = @Today;
GO

-- Check 8: Check last 7 days
PRINT '=== LAST 7 DAYS RECORDS ===';
SELECT 
    CAST(AttendanceDate AS DATE) as Date,
    Status,
    COUNT(*) as Count
FROM AttendanceRecords
WHERE AttendanceDate >= DATEADD(DAY, -7, CAST(GETDATE() AS DATE))
GROUP BY CAST(AttendanceDate AS DATE), Status
ORDER BY Date DESC;
GO

-- Check 9: Check for NULL dates
PRINT '=== NULL DATE CHECK ===';
SELECT COUNT(*) as NullDateCount FROM AttendanceRecords WHERE AttendanceDate IS NULL;
GO

-- Check 10: Sample data for debugging
PRINT '=== SAMPLE DATA FOR DEBUGGING ===';
SELECT TOP 5 * FROM AttendanceRecords;
GO

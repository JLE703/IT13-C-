-- COMPREHENSIVE ATTENDANCE DIAGNOSTIC
USE EMIS_DB;
GO

PRINT '========== DIAGNOSTIC REPORT =========='
PRINT ''

-- 1. Check if tables exist
PRINT '1. TABLE EXISTENCE CHECK:'
IF OBJECT_ID('Employees', 'U') IS NOT NULL
    PRINT '   ✓ Employees table EXISTS'
ELSE
    PRINT '   ✗ Employees table MISSING'

IF OBJECT_ID('AttendanceRecords', 'U') IS NOT NULL
    PRINT '   ✓ AttendanceRecords table EXISTS'
ELSE
    PRINT '   ✗ AttendanceRecords table MISSING'

PRINT ''

-- 2. Count records
PRINT '2. RECORD COUNTS:'
SELECT '   Employees: ' + CAST(COUNT(*) AS VARCHAR) FROM Employees;
SELECT '   AttendanceRecords: ' + CAST(COUNT(*) AS VARCHAR) FROM AttendanceRecords;

PRINT ''

-- 3. Check Employees
PRINT '3. EMPLOYEES DATA:'
SELECT TOP 5 
    'ID: ' + CAST(Id AS VARCHAR) + ', EmployeeId: ' + EmployeeId + ', Name: ' + FirstName + ' ' + LastName
FROM Employees;

PRINT ''

-- 4. Check Attendance Records
PRINT '4. ATTENDANCE RECORDS DATA:'
SELECT TOP 5 
    'ID: ' + CAST(AttendanceId AS VARCHAR) + ', EmpId: ' + EmployeeId + ', Date: ' + CAST(AttendanceDate AS VARCHAR) + ', Status: ' + ISNULL(Status, 'NULL')
FROM AttendanceRecords
ORDER BY AttendanceDate DESC;

PRINT ''

-- 5. Check for NULL values
PRINT '5. NULL VALUES CHECK:'
SELECT 'AttendanceRecords with NULL EmployeeId: ' + CAST(COUNT(*) AS VARCHAR)
FROM AttendanceRecords
WHERE EmployeeId IS NULL;

SELECT 'AttendanceRecords with NULL AttendanceDate: ' + CAST(COUNT(*) AS VARCHAR)
FROM AttendanceRecords
WHERE AttendanceDate IS NULL;

PRINT ''

-- 6. Check foreign key relationships
PRINT '6. FOREIGN KEY CHECK:'
SELECT 'Attendance records with valid EmployeeId: ' + CAST(COUNT(*) AS VARCHAR)
FROM AttendanceRecords ar
WHERE EXISTS (SELECT 1 FROM Employees e WHERE e.EmployeeId = ar.EmployeeId);

SELECT 'Attendance records with INVALID EmployeeId: ' + CAST(COUNT(*) AS VARCHAR)
FROM AttendanceRecords ar
WHERE NOT EXISTS (SELECT 1 FROM Employees e WHERE e.EmployeeId = ar.EmployeeId);

PRINT ''

-- 7. Show all columns in AttendanceRecords
PRINT '7. ATTENDANCERECORDS SCHEMA:'
SELECT 'Column: ' + COLUMN_NAME + ', Type: ' + DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'AttendanceRecords'
ORDER BY ORDINAL_POSITION;

PRINT ''
PRINT '========== END DIAGNOSTIC =========='

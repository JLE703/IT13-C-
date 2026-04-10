-- Delete Employee Records Script
-- This script deletes EMP001 (John Doe) and EMP002 (Jane Smith) and all their related data

-- Delete attendance records for EMP001 and EMP002
DELETE FROM AttendanceRecords WHERE EmployeeId IN ('EMP001', 'EMP002');

-- Delete leave requests for EMP001 and EMP002
DELETE FROM LeaveRequests WHERE EmployeeId IN ('EMP001', 'EMP002');

-- Delete payroll records for EMP001 and EMP002
DELETE FROM Payrolls WHERE EmployeeId IN ('EMP001', 'EMP002');

-- Delete leave balance records for EMP001 and EMP002
DELETE FROM LeaveBalances WHERE EmployeeId IN ('EMP001', 'EMP002');

-- Finally, delete the employee records
DELETE FROM Employees WHERE EmployeeId IN ('EMP001', 'EMP002');

-- Verify deletion
SELECT 'Remaining employees:' AS Status;
SELECT EmployeeId, FirstName, LastName, Email FROM Employees;

PRINT 'EMP001 and EMP002 have been successfully deleted along with all related records.';

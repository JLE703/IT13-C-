-- Remove Foreign Key Constraint from AttendanceRecords
-- This allows recording attendance for any employee ID, not just those in the Employees table

USE EMIS_DB;

-- Drop the foreign key constraint
ALTER TABLE AttendanceRecords
DROP CONSTRAINT FK_AttendanceRecords_Employees_EmployeeId;

-- Drop the index
DROP INDEX IX_AttendanceRecords_EmployeeId ON AttendanceRecords;

-- Recreate the index without the foreign key
CREATE INDEX IX_AttendanceRecords_EmployeeId ON AttendanceRecords(EmployeeId);

PRINT 'Foreign key constraint removed successfully!';
PRINT 'You can now record attendance for any employee ID.';

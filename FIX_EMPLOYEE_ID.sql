-- Fix corrupted EmployeeId for johnlee11
UPDATE Employees SET EmployeeId = 'EMP005' WHERE Email = 'johnlee11@gmail.com';

-- Update all attendance records to use the correct EmployeeId
UPDATE AttendanceRecords SET EmployeeId = 'EMP005' WHERE EmployeeId = '549.355';

-- Verify the changes
SELECT TOP 5 EmployeeId, FirstName, LastName, Email FROM Employees WHERE Email = 'johnlee11@gmail.com';
SELECT TOP 5 AttendanceId, EmployeeId, AttendanceDate, Status, IsLate FROM AttendanceRecords WHERE EmployeeId = 'EMP005';

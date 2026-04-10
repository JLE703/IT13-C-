-- Add sample attendance records for testing
-- Make sure you have at least one employee in the Employees table first

-- Insert sample attendance records
INSERT INTO AttendanceRecords (EmployeeId, AttendanceDate, TimeIn, TimeOut, Status, IsLate, LateMinutes, CreatedDate, IsVerified, VerifiedDate)
VALUES 
('EMP001', CAST(GETDATE() AS DATE), '09:00:00 AM', '05:00:00 PM', 'Present', 0, 0, GETDATE(), 1, GETDATE()),
('EMP001', CAST(GETDATE() - 1 AS DATE), '09:15:00 AM', '05:00:00 PM', 'Late', 1, 15, GETDATE(), 1, GETDATE()),
('EMP001', CAST(GETDATE() - 2 AS DATE), '09:00:00 AM', NULL, 'Present', 0, 0, GETDATE(), 0, NULL),
('EMP001', CAST(GETDATE() - 3 AS DATE), NULL, NULL, 'Absent', 0, 0, GETDATE(), 0, NULL),
('EMP001', CAST(GETDATE() - 4 AS DATE), '09:30:00 AM', '05:15:00 PM', 'Late', 1, 30, GETDATE(), 1, GETDATE()),
('EMP001', CAST(GETDATE() - 5 AS DATE), '08:45:00 AM', '04:45:00 PM', 'Present', 0, 0, GETDATE(), 1, GETDATE()),
('EMP001', CAST(GETDATE() - 6 AS DATE), '09:00:00 AM', '05:00:00 PM', 'Present', 0, 0, GETDATE(), 1, GETDATE());

SELECT 'Attendance records added successfully!' AS Message;
SELECT COUNT(*) AS TotalRecords FROM AttendanceRecords;

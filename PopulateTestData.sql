-- Direct SQL to populate test attendance data
USE EMIS_DB;
GO

-- Check and insert employees if needed
IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeId = 'EMP001')
BEGIN
    INSERT INTO Employees (EmployeeId, FirstName, LastName, Email, Position, Department, EmploymentType, WorkSchedule, JoiningDate, IsActive, CreatedDate)
    VALUES 
        ('EMP001', 'John', 'Lee', 'john@example.com', 'Developer', 'IT', 'Full-Time', '9-5', CAST(GETDATE() AS DATE), 1, GETDATE()),
        ('EMP002', 'Jane', 'Smith', 'jane@example.com', 'Manager', 'HR', 'Full-Time', '9-5', CAST(GETDATE() AS DATE), 1, GETDATE()),
        ('EMP003', 'Mike', 'Johnson', 'mike@example.com', 'Analyst', 'Finance', 'Full-Time', '9-5', CAST(GETDATE() AS DATE), 1, GETDATE()),
        ('EMP004', 'Sarah', 'Williams', 'sarah@example.com', 'Designer', 'IT', 'Full-Time', '9-5', CAST(GETDATE() AS DATE), 1, GETDATE()),
        ('EMP005', 'Tom', 'Brown', 'tom@example.com', 'Executive', 'Marketing', 'Full-Time', '9-5', CAST(GETDATE() AS DATE), 1, GETDATE());
END

-- Clear old attendance records
DELETE FROM AttendanceRecords;

-- Insert attendance data for last 7 days
DECLARE @i INT = 0;
DECLARE @j INT = 0;
DECLARE @Date DATE;
DECLARE @EmployeeId NVARCHAR(50);

WHILE @i < 7
BEGIN
    SET @Date = DATEADD(DAY, -6 + @i, CAST(GETDATE() AS DATE));
    SET @j = 0;
    
    WHILE @j < 5
    BEGIN
        SET @EmployeeId = 'EMP' + RIGHT('00' + CAST(@j + 1 AS VARCHAR(2)), 3);
        
        INSERT INTO AttendanceRecords (EmployeeId, AttendanceDate, TimeIn, TimeOut, Status, IsLate, LateMinutes, CreatedDate)
        VALUES (
            @EmployeeId,
            @Date,
            DATEADD(HOUR, 9, @Date),
            DATEADD(HOUR, 17, @Date),
            CASE WHEN @j % 5 = 0 THEN 'Absent' WHEN @j % 4 = 0 THEN 'Late' ELSE 'Present' END,
            CASE WHEN @j % 4 = 0 THEN 1 ELSE 0 END,
            CASE WHEN @j % 4 = 0 THEN 15 ELSE 0 END,
            GETDATE()
        );
        
        SET @j = @j + 1;
    END
    
    SET @i = @i + 1;
END

-- Verify
SELECT COUNT(*) as TotalRecords FROM AttendanceRecords;
SELECT CAST(AttendanceDate AS DATE) as Date, COUNT(*) as RecordCount FROM AttendanceRecords GROUP BY CAST(AttendanceDate AS DATE) ORDER BY Date DESC;

GO

$connectionString = "Server=LAPTOP-L8C0LUB2\SQLEXPRESS01;Database=EMIS_DB;Integrated Security=true;"
$sqlConnection = New-Object System.Data.SqlClient.SqlConnection
$sqlConnection.ConnectionString = $connectionString

try {
    $sqlConnection.Open()
    Write-Host "Connected to database successfully"
    
    # Create command
    $sqlCommand = $sqlConnection.CreateCommand()
    
    # Insert employees
    $sqlCommand.CommandText = @"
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
"@
    
    $sqlCommand.ExecuteNonQuery()
    Write-Host "Employees inserted/verified"
    
    # Clear attendance records
    $sqlCommand.CommandText = "DELETE FROM AttendanceRecords;"
    $sqlCommand.ExecuteNonQuery()
    Write-Host "Cleared old attendance records"
    
    # Insert attendance data
    $sqlCommand.CommandText = @"
    DECLARE @i INT = 0;
    DECLARE @j INT = 0;
    DECLARE @Date DATE;
    DECLARE @DateTime DATETIME;
    DECLARE @EmployeeId NVARCHAR(50);
    
    WHILE @i < 7
    BEGIN
        SET @Date = DATEADD(DAY, -6 + @i, CAST(GETDATE() AS DATE));
        SET @DateTime = CAST(@Date AS DATETIME);
        SET @j = 0;
        
        WHILE @j < 5
        BEGIN
            SET @EmployeeId = 'EMP' + RIGHT('00' + CAST(@j + 1 AS VARCHAR(2)), 3);
            
            INSERT INTO AttendanceRecords (EmployeeId, AttendanceDate, TimeIn, TimeOut, Status, IsLate, LateMinutes, CreatedDate)
            VALUES (
                @EmployeeId,
                @Date,
                DATEADD(HOUR, 9, @DateTime),
                DATEADD(HOUR, 17, @DateTime),
                CASE WHEN @j % 5 = 0 THEN 'Absent' WHEN @j % 4 = 0 THEN 'Late' ELSE 'Present' END,
                CASE WHEN @j % 4 = 0 THEN 1 ELSE 0 END,
                CASE WHEN @j % 4 = 0 THEN 15 ELSE 0 END,
                GETDATE()
            );
            
            SET @j = @j + 1;
        END
        
        SET @i = @i + 1;
    END
"@
    
    $sqlCommand.ExecuteNonQuery()
    Write-Host "Attendance records inserted"
    
    # Verify data
    $sqlCommand.CommandText = "SELECT COUNT(*) as TotalRecords FROM AttendanceRecords;"
    $result = $sqlCommand.ExecuteScalar()
    Write-Host "Total attendance records: $result"
    
    Write-Host "Test data insertion completed successfully!"
}
catch {
    Write-Host "Error: $_"
}
finally {
    $sqlConnection.Close()
}

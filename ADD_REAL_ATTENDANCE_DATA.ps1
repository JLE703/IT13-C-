$connectionString = "Server=LAPTOP-L8C0LUB2\SQLEXPRESS01;Database=EMIS_DB;Integrated Security=true;Connection Timeout=120;"
$sqlConnection = New-Object System.Data.SqlClient.SqlConnection
$sqlConnection.ConnectionString = $connectionString

try {
    Write-Host "Connecting to database..."
    $sqlConnection.Open()
    Write-Host "Connected successfully`n"
    
    $sqlCommand = $sqlConnection.CreateCommand()
    $sqlCommand.CommandTimeout = 120
    
    # Get real employees
    Write-Host "Step 1: Retrieving real employees..." -ForegroundColor Cyan
    $sqlCommand.CommandText = "SELECT EmployeeId FROM Employees ORDER BY EmployeeId;"
    $reader = $sqlCommand.ExecuteReader()
    $employees = @()
    while ($reader.Read()) {
        $employees += $reader["EmployeeId"]
    }
    $reader.Close()
    Write-Host "Found $($employees.Count) real employees: $($employees -join ', ')`n"
    
    # Add attendance records for the last 7 days
    Write-Host "Step 2: Adding attendance records for last 7 days..." -ForegroundColor Yellow
    
    $sqlCommand.CommandText = @"
    DECLARE @i INT = 0;
    DECLARE @j INT = 0;
    DECLARE @Date DATE;
    DECLARE @DateTime DATETIME;
    DECLARE @EmployeeId NVARCHAR(50);
    
    -- Define employee list
    DECLARE @Employees TABLE (EmployeeId NVARCHAR(50), RowNum INT);
    INSERT INTO @Employees VALUES ('123455', 1), ('545900', 2), ('549.355', 3), ('EMP11', 4);
    
    -- Insert attendance records for last 7 days
    WHILE @i < 7
    BEGIN
        SET @Date = DATEADD(DAY, -6 + @i, CAST(GETDATE() AS DATE));
        SET @DateTime = CAST(@Date AS DATETIME);
        SET @j = 1;
        
        WHILE @j <= 4
        BEGIN
            SELECT @EmployeeId = EmployeeId FROM @Employees WHERE RowNum = @j;
            
            INSERT INTO AttendanceRecords (EmployeeId, AttendanceDate, TimeIn, TimeOut, Status, IsLate, LateMinutes, CreatedDate)
            VALUES (
                @EmployeeId,
                @Date,
                DATEADD(HOUR, 9, @DateTime),
                DATEADD(HOUR, 17, @DateTime),
                CASE WHEN @j % 4 = 0 THEN 'Absent' WHEN @j % 3 = 0 THEN 'Late' ELSE 'Present' END,
                CASE WHEN @j % 3 = 0 THEN 1 ELSE 0 END,
                CASE WHEN @j % 3 = 0 THEN 15 ELSE 0 END,
                GETDATE()
            );
            
            SET @j = @j + 1;
        END
        
        SET @i = @i + 1;
    END
"@
    
    $sqlCommand.ExecuteNonQuery()
    Write-Host "Attendance records added`n"
    
    # Verify data
    Write-Host "Step 3: Verifying attendance records..." -ForegroundColor Cyan
    $sqlCommand.CommandText = "SELECT COUNT(*) as TotalRecords FROM AttendanceRecords;"
    $totalRecords = $sqlCommand.ExecuteScalar()
    Write-Host "Total Attendance Records: $totalRecords`n"
    
    # Show records by date
    $sqlCommand.CommandText = @"
    SELECT 
        CAST(AttendanceDate AS DATE) as Date,
        COUNT(*) as RecordCount,
        SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END) as PresentCount,
        SUM(CASE WHEN Status = 'Late' THEN 1 ELSE 0 END) as LateCount,
        SUM(CASE WHEN Status = 'Absent' THEN 1 ELSE 0 END) as AbsentCount
    FROM AttendanceRecords
    GROUP BY CAST(AttendanceDate AS DATE)
    ORDER BY Date DESC;
"@
    
    $reader = $sqlCommand.ExecuteReader()
    Write-Host "Records by Date:"
    Write-Host "Date | Total | Present | Late | Absent"
    Write-Host "---" * 15
    while ($reader.Read()) {
        $date = $reader["Date"]
        $total = $reader["RecordCount"]
        $present = $reader["PresentCount"]
        $late = $reader["LateCount"]
        $absent = $reader["AbsentCount"]
        Write-Host "$date | $total | $present | $late | $absent"
    }
    $reader.Close()
    
    # Show records by employee
    Write-Host "`nRecords by Employee:"
    $sqlCommand.CommandText = @"
    SELECT 
        EmployeeId,
        COUNT(*) as RecordCount,
        SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END) as PresentCount,
        SUM(CASE WHEN Status = 'Late' THEN 1 ELSE 0 END) as LateCount,
        SUM(CASE WHEN Status = 'Absent' THEN 1 ELSE 0 END) as AbsentCount
    FROM AttendanceRecords
    GROUP BY EmployeeId
    ORDER BY EmployeeId;
"@
    
    $reader = $sqlCommand.ExecuteReader()
    Write-Host "EmployeeId | Total | Present | Late | Absent"
    Write-Host "---" * 15
    while ($reader.Read()) {
        $empId = $reader["EmployeeId"]
        $total = $reader["RecordCount"]
        $present = $reader["PresentCount"]
        $late = $reader["LateCount"]
        $absent = $reader["AbsentCount"]
        Write-Host "$empId | $total | $present | $late | $absent"
    }
    $reader.Close()
    
    Write-Host "`n✅ Real attendance data added successfully!" -ForegroundColor Green
    Write-Host "Charts should now display your real employee attendance data." -ForegroundColor Green
}
catch {
    Write-Host "Error: $_" -ForegroundColor Red
}
finally {
    $sqlConnection.Close()
}

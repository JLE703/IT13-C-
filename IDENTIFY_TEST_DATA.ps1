$connectionString = "Server=LAPTOP-L8C0LUB2\SQLEXPRESS01;Database=EMIS_DB;Integrated Security=true;Connection Timeout=120;"
$sqlConnection = New-Object System.Data.SqlClient.SqlConnection
$sqlConnection.ConnectionString = $connectionString

try {
    Write-Host "Connecting to database..."
    $sqlConnection.Open()
    Write-Host "Connected successfully`n"
    
    $sqlCommand = $sqlConnection.CreateCommand()
    $sqlCommand.CommandTimeout = 120
    
    # Check Employees
    Write-Host "=== EMPLOYEES ===" -ForegroundColor Cyan
    $sqlCommand.CommandText = "SELECT EmployeeId, FirstName, LastName, Department, CreatedDate FROM Employees ORDER BY CreatedDate DESC;"
    $reader = $sqlCommand.ExecuteReader()
    Write-Host "EmployeeId | FirstName | LastName | Department | CreatedDate"
    Write-Host "---" * 20
    while ($reader.Read()) {
        $empId = $reader["EmployeeId"]
        $firstName = $reader["FirstName"]
        $lastName = $reader["LastName"]
        $dept = $reader["Department"]
        $created = $reader["CreatedDate"]
        Write-Host "$empId | $firstName | $lastName | $dept | $created"
    }
    $reader.Close()
    
    # Check Attendance Records
    Write-Host "`n=== ATTENDANCE RECORDS ===" -ForegroundColor Cyan
    $sqlCommand.CommandText = "SELECT COUNT(*) as TotalRecords FROM AttendanceRecords;"
    $totalRecords = $sqlCommand.ExecuteScalar()
    Write-Host "Total Attendance Records: $totalRecords"
    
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
    Write-Host "`nDate | Total | Present | Late | Absent"
    Write-Host "---" * 20
    while ($reader.Read()) {
        $date = $reader["Date"]
        $total = $reader["RecordCount"]
        $present = $reader["PresentCount"]
        $late = $reader["LateCount"]
        $absent = $reader["AbsentCount"]
        Write-Host "$date | $total | $present | $late | $absent"
    }
    $reader.Close()
    
    # Check for test employees (EMP001-EMP005)
    Write-Host "`n=== TEST EMPLOYEES DETECTION ===" -ForegroundColor Yellow
    $sqlCommand.CommandText = "SELECT COUNT(*) as TestCount FROM Employees WHERE EmployeeId IN ('EMP001', 'EMP002', 'EMP003', 'EMP004', 'EMP005');"
    $testCount = $sqlCommand.ExecuteScalar()
    Write-Host "Test Employees Found (EMP001-EMP005): $testCount"
    
    # Check for test data by date
    Write-Host "`n=== ATTENDANCE BY EMPLOYEE ===" -ForegroundColor Cyan
    $sqlCommand.CommandText = @"
    SELECT 
        EmployeeId,
        COUNT(*) as RecordCount,
        MIN(AttendanceDate) as FirstDate,
        MAX(AttendanceDate) as LastDate
    FROM AttendanceRecords
    GROUP BY EmployeeId
    ORDER BY EmployeeId;
"@
    $reader = $sqlCommand.ExecuteReader()
    Write-Host "EmployeeId | RecordCount | FirstDate | LastDate"
    Write-Host "---" * 20
    while ($reader.Read()) {
        $empId = $reader["EmployeeId"]
        $count = $reader["RecordCount"]
        $firstDate = $reader["FirstDate"]
        $lastDate = $reader["LastDate"]
        Write-Host "$empId | $count | $firstDate | $lastDate"
    }
    $reader.Close()
    
    Write-Host "`nDiagnostic complete!"
}
catch {
    Write-Host "Error: $_" -ForegroundColor Red
}
finally {
    $sqlConnection.Close()
}

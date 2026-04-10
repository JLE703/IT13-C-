$connectionString = "Server=LAPTOP-L8C0LUB2\SQLEXPRESS01;Database=EMIS_DB;Integrated Security=true;Connection Timeout=120;"
$sqlConnection = New-Object System.Data.SqlClient.SqlConnection
$sqlConnection.ConnectionString = $connectionString

try {
    Write-Host "Connecting to database..."
    $sqlConnection.Open()
    Write-Host "Connected successfully`n"
    
    $sqlCommand = $sqlConnection.CreateCommand()
    $sqlCommand.CommandTimeout = 120
    
    # Step 1: Remove all attendance records for test employees
    Write-Host "Step 1: Removing attendance records for test employees (EMP001-EMP005)..." -ForegroundColor Yellow
    $sqlCommand.CommandText = @"
    DELETE FROM AttendanceRecords 
    WHERE EmployeeId IN ('EMP001', 'EMP002', 'EMP003', 'EMP004', 'EMP005');
"@
    $rowsDeleted = $sqlCommand.ExecuteNonQuery()
    Write-Host "Deleted $rowsDeleted attendance records`n"
    
    # Step 2: Remove test employees
    Write-Host "Step 2: Removing test employees (EMP001-EMP005)..." -ForegroundColor Yellow
    $sqlCommand.CommandText = @"
    DELETE FROM Employees 
    WHERE EmployeeId IN ('EMP001', 'EMP002', 'EMP003', 'EMP004', 'EMP005');
"@
    $employeesDeleted = $sqlCommand.ExecuteNonQuery()
    Write-Host "Deleted $employeesDeleted test employees`n"
    
    # Step 3: Verify remaining data
    Write-Host "Step 3: Verifying remaining data..." -ForegroundColor Cyan
    
    $sqlCommand.CommandText = "SELECT COUNT(*) as TotalEmployees FROM Employees;"
    $totalEmployees = $sqlCommand.ExecuteScalar()
    Write-Host "Total Employees Remaining: $totalEmployees"
    
    $sqlCommand.CommandText = "SELECT COUNT(*) as TotalRecords FROM AttendanceRecords;"
    $totalRecords = $sqlCommand.ExecuteScalar()
    Write-Host "Total Attendance Records Remaining: $totalRecords`n"
    
    # Step 4: Show remaining employees
    Write-Host "Remaining Employees:" -ForegroundColor Cyan
    $sqlCommand.CommandText = "SELECT EmployeeId, FirstName, LastName, Department FROM Employees ORDER BY EmployeeId;"
    $reader = $sqlCommand.ExecuteReader()
    Write-Host "EmployeeId | FirstName | LastName | Department"
    Write-Host "---" * 20
    while ($reader.Read()) {
        $empId = $reader["EmployeeId"]
        $firstName = $reader["FirstName"]
        $lastName = $reader["LastName"]
        $dept = $reader["Department"]
        Write-Host "$empId | $firstName | $lastName | $dept"
    }
    $reader.Close()
    
    # Step 5: Show remaining attendance records
    Write-Host "`nRemaining Attendance Records:" -ForegroundColor Cyan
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
    if (!$reader.HasRows) {
        Write-Host "No attendance records found"
    } else {
        while ($reader.Read()) {
            $empId = $reader["EmployeeId"]
            $count = $reader["RecordCount"]
            $firstDate = $reader["FirstDate"]
            $lastDate = $reader["LastDate"]
            Write-Host "$empId | $count | $firstDate | $lastDate"
        }
    }
    $reader.Close()
    
    Write-Host "`n✅ All test data removed successfully!" -ForegroundColor Green
    Write-Host "System is now based entirely on real database records." -ForegroundColor Green
}
catch {
    Write-Host "Error: $_" -ForegroundColor Red
}
finally {
    $sqlConnection.Close()
}

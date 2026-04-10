$connectionString = "Server=LAPTOP-L8C0LUB2\SQLEXPRESS01;Database=EMIS_DB;Integrated Security=true;"
$sqlConnection = New-Object System.Data.SqlClient.SqlConnection
$sqlConnection.ConnectionString = $connectionString

try {
    $sqlConnection.Open()
    Write-Host "Connected to database"
    
    $sqlCommand = $sqlConnection.CreateCommand()
    
    # Check total attendance records
    $sqlCommand.CommandText = "SELECT COUNT(*) as TotalRecords FROM AttendanceRecords;"
    $result = $sqlCommand.ExecuteScalar()
    Write-Host "Total AttendanceRecords: $result"
    
    # Check records by date
    $sqlCommand.CommandText = @"
    SELECT TOP 20
        CAST(AttendanceDate AS DATE) as Date,
        Status,
        COUNT(*) as Count
    FROM AttendanceRecords
    GROUP BY CAST(AttendanceDate AS DATE), Status
    ORDER BY Date DESC;
"@
    
    $reader = $sqlCommand.ExecuteReader()
    Write-Host "`nRecords by Date and Status:"
    while ($reader.Read()) {
        $date = $reader["Date"]
        $status = $reader["Status"]
        $count = $reader["Count"]
        Write-Host "  $date - $($status): $count"
    }
    $reader.Close()
    
    # Check sample records
    $sqlCommand.CommandText = "SELECT TOP 5 * FROM AttendanceRecords ORDER BY CreatedDate DESC;"
    $reader = $sqlCommand.ExecuteReader()
    Write-Host "`nSample Records:"
    while ($reader.Read()) {
        $empId = $reader["EmployeeId"]
        $date = $reader["AttendanceDate"]
        $status = $reader["Status"]
        Write-Host "  $empId - $date - $status"
    }
    $reader.Close()
}
catch {
    Write-Host "Error: $_"
}
finally {
    $sqlConnection.Close()
}

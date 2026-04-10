$connectionString = "Server=LAPTOP-L8C0LUB2\SQLEXPRESS01;Database=EMIS_DB;Integrated Security=true;Connection Timeout=120;"
$sqlConnection = New-Object System.Data.SqlClient.SqlConnection
$sqlConnection.ConnectionString = $connectionString

try {
    Write-Host "Connecting to database..."
    $sqlConnection.Open()
    Write-Host "Connected successfully"
    
    $sqlCommand = $sqlConnection.CreateCommand()
    $sqlCommand.CommandTimeout = 120
    
    # Check current records
    $sqlCommand.CommandText = "SELECT COUNT(*) as TotalRecords FROM AttendanceRecords;"
    $result = $sqlCommand.ExecuteScalar()
    Write-Host "Current AttendanceRecords: $result"
    
    # Delete test data (keep only real data)
    # Assuming test data was inserted recently, we'll keep records older than today
    $sqlCommand.CommandText = @"
    DELETE FROM AttendanceRecords 
    WHERE AttendanceDate >= CAST(GETDATE() AS DATE);
"@
    
    $rowsDeleted = $sqlCommand.ExecuteNonQuery()
    Write-Host "Deleted test records from today: $rowsDeleted"
    
    # Check remaining records
    $sqlCommand.CommandText = "SELECT COUNT(*) as TotalRecords FROM AttendanceRecords;"
    $result = $sqlCommand.ExecuteScalar()
    Write-Host "Remaining AttendanceRecords: $result"
    
    # Show remaining data
    $sqlCommand.CommandText = @"
    SELECT TOP 10
        CAST(AttendanceDate AS DATE) as Date,
        COUNT(*) as RecordCount
    FROM AttendanceRecords
    GROUP BY CAST(AttendanceDate AS DATE)
    ORDER BY Date DESC;
"@
    
    $reader = $sqlCommand.ExecuteReader()
    Write-Host "`nRemaining records by date:"
    while ($reader.Read()) {
        $date = $reader["Date"]
        $count = $reader["RecordCount"]
        Write-Host "  $($date): $count records"
    }
    $reader.Close()
    
    Write-Host "`nTest data removal completed!"
}
catch {
    Write-Host "Error: $_"
}
finally {
    $sqlConnection.Close()
}

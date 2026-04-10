# Super Admin Setup Script
# This script creates the super admin user in the database

param(
    [string]$ServerName = "LAPTOP-L8C0LUB2\SQLEXPRESS01",
    [string]$DatabaseName = "EMIS_DB",
    [string]$Email = "superadmin@example.com",
    [string]$Password = "password123",
    [string]$FirstName = "Super",
    [string]$LastName = "Admin"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Super Admin Setup Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Hash the password using SHA256
function Get-SHA256Hash {
    param([string]$Text)
    $bytes = [System.Text.Encoding]::UTF8.GetBytes($Text)
    $sha256 = [System.Security.Cryptography.SHA256]::Create()
    $hash = $sha256.ComputeHash($bytes)
    $base64 = [Convert]::ToBase64String($hash)
    return $base64
}

Write-Host "Step 1: Hashing password..." -ForegroundColor Yellow
$passwordHash = Get-SHA256Hash $Password
Write-Host "Password hash: $passwordHash" -ForegroundColor Green
Write-Host ""

Write-Host "Step 2: Connecting to database..." -ForegroundColor Yellow
Write-Host "Server: $ServerName" -ForegroundColor Gray
Write-Host "Database: $DatabaseName" -ForegroundColor Gray
Write-Host ""

# SQL Connection
$connectionString = "Server=$ServerName;Database=$DatabaseName;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;"

$connection = New-Object System.Data.SqlClient.SqlConnection
$connection.ConnectionString = $connectionString

try {
    $connection.Open()
    Write-Host "✓ Connected to database successfully" -ForegroundColor Green
    Write-Host ""
}
catch {
    Write-Host "✗ Failed to connect to database" -ForegroundColor Red
    Write-Host "Error: $_" -ForegroundColor Red
    exit 1
}

# Check if user already exists
Write-Host "Step 3: Checking if user already exists..." -ForegroundColor Yellow
$checkQuery = "SELECT COUNT(*) as Count FROM Users WHERE Email = @Email"
$command = New-Object System.Data.SqlClient.SqlCommand($checkQuery, $connection)
$command.Parameters.AddWithValue("@Email", $Email) | Out-Null
$result = $command.ExecuteScalar()

if ($result -gt 0) {
    Write-Host "User already exists. Updating role to SuperAdmin..." -ForegroundColor Yellow
    $updateQuery = "UPDATE Users SET Role = 'SuperAdmin' WHERE Email = @Email"
    $command = New-Object System.Data.SqlClient.SqlCommand($updateQuery, $connection)
    $command.Parameters.AddWithValue("@Email", $Email) | Out-Null
    $command.ExecuteNonQuery() | Out-Null
    Write-Host "✓ User role updated to SuperAdmin" -ForegroundColor Green
}
else {
    Write-Host "User does not exist. Creating new super admin user..." -ForegroundColor Yellow
    $insertQuery = @"
INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Role, IsActive, CreatedAt)
VALUES (@Email, @PasswordHash, @FirstName, @LastName, 'SuperAdmin', 1, GETDATE())
"@
    $command = New-Object System.Data.SqlClient.SqlCommand($insertQuery, $connection)
    $command.Parameters.AddWithValue("@Email", $Email) | Out-Null
    $command.Parameters.AddWithValue("@PasswordHash", $passwordHash) | Out-Null
    $command.Parameters.AddWithValue("@FirstName", $FirstName) | Out-Null
    $command.Parameters.AddWithValue("@LastName", $LastName) | Out-Null
    $command.ExecuteNonQuery() | Out-Null
    Write-Host "✓ Super admin user created successfully" -ForegroundColor Green
}

Write-Host ""

# Verify the user
Write-Host "Step 4: Verifying super admin user..." -ForegroundColor Yellow
$verifyQuery = "SELECT Id, Email, FirstName, LastName, Role, IsActive, CreatedAt FROM Users WHERE Email = @Email"
$command = New-Object System.Data.SqlClient.SqlCommand($verifyQuery, $connection)
$command.Parameters.AddWithValue("@Email", $Email) | Out-Null
$reader = $command.ExecuteReader()

if ($reader.Read()) {
    Write-Host "✓ Super Admin User Details:" -ForegroundColor Green
    Write-Host "  ID: $($reader['Id'])" -ForegroundColor Gray
    Write-Host "  Email: $($reader['Email'])" -ForegroundColor Gray
    Write-Host "  Name: $($reader['FirstName']) $($reader['LastName'])" -ForegroundColor Gray
    Write-Host "  Role: $($reader['Role'])" -ForegroundColor Green
    Write-Host "  Active: $($reader['IsActive'])" -ForegroundColor Gray
    Write-Host "  Created: $($reader['CreatedAt'])" -ForegroundColor Gray
}
else {
    Write-Host "✗ Failed to verify user" -ForegroundColor Red
}

$reader.Close()
$connection.Close()

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Setup Complete!" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Super Admin Credentials:" -ForegroundColor Yellow
Write-Host "  Email: $Email" -ForegroundColor Gray
Write-Host "  Password: $Password" -ForegroundColor Gray
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "  1. Build the project: dotnet build" -ForegroundColor Gray
Write-Host "  2. Run the application: dotnet run" -ForegroundColor Gray
Write-Host "  3. Login with the super admin credentials" -ForegroundColor Gray
Write-Host ""

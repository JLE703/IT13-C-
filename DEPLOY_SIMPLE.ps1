# Simple ASD System Deployment to MonsterASP.NET
param(
    [string]$FtpHost = "eis46913.runasp.net",
    [string]$FtpUsername = "eis46913",
    [string]$FtpPassword = "Jm97bH5",
    [string]$SqlServer = "db35293.databaseasp.net",
    [string]$SqlDatabase = "db35293",
    [string]$SqlUsername = "db35293",
    [string]$SqlPassword = "Jm97bH5"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "ASD System - MonsterASP.NET Deployment" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Verify published files
Write-Host "Step 1: Verifying published files..." -ForegroundColor Cyan
$PublishPath = "c:\Users\user\source\repos\ASD\ASD.Web\publish"
if (Test-Path $PublishPath) {
    $FileCount = (Get-ChildItem -Path $PublishPath -Recurse | Measure-Object).Count
    Write-Host "OK: Found $FileCount files" -ForegroundColor Green
} else {
    Write-Host "ERROR: Publish folder not found" -ForegroundColor Red
    exit 1
}
Write-Host ""

# Step 2: Upload files via FTP
Write-Host "Step 2: Uploading files via FTP..." -ForegroundColor Cyan
Write-Host "Host: $FtpHost" -ForegroundColor Green
Write-Host "User: $FtpUsername" -ForegroundColor Green

try {
    $SecurePassword = ConvertTo-SecureString $FtpPassword -AsPlainText -Force
    $FtpCredential = New-Object System.Management.Automation.PSCredential($FtpUsername, $SecurePassword)
    
    $FtpUri = "ftp://$FtpHost/www.root"
    $WebClient = New-Object System.Net.WebClient
    $WebClient.Credentials = $FtpCredential
    
    $UploadCount = 0
    Get-ChildItem -Path $PublishPath -Recurse -File | ForEach-Object {
        $RelativePath = $_.FullName.Substring($PublishPath.Length + 1)
        $RemotePath = "$FtpUri/$RelativePath".Replace('\', '/')
        
        try {
            Write-Host "Uploading: $RelativePath" -ForegroundColor Green
            $WebClient.UploadFile($RemotePath, $_.FullName)
            $UploadCount++
        } catch {
            Write-Host "Warning: $_" -ForegroundColor Yellow
        }
    }
    
    Write-Host "OK: Uploaded $UploadCount files" -ForegroundColor Green
} catch {
    Write-Host "ERROR: FTP upload failed: $_" -ForegroundColor Red
    exit 1
}
Write-Host ""

# Step 3: Update connection string
Write-Host "Step 3: Creating appsettings.Production.json..." -ForegroundColor Cyan
$ConnectionString = "Server=$SqlServer;Database=$SqlDatabase;User Id=$SqlUsername;Password=$SqlPassword;TrustServerCertificate=true;"

$AppSettingsContent = @"
{
  "ConnectionStrings": {
    "DefaultConnection": "$ConnectionString"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
"@

$AppSettingsPath = "$PublishPath\appsettings.Production.json"
Set-Content -Path $AppSettingsPath -Value $AppSettingsContent -Encoding UTF8
Write-Host "OK: Configuration file created" -ForegroundColor Green
Write-Host ""

# Step 4: Create database tables
Write-Host "Step 4: Setting up database..." -ForegroundColor Cyan

try {
    $SqlConnection = New-Object System.Data.SqlClient.SqlConnection
    $SqlConnection.ConnectionString = "Server=$SqlServer;Database=$SqlDatabase;User Id=$SqlUsername;Password=$SqlPassword;TrustServerCertificate=true;"
    $SqlConnection.Open()
    
    $CreateTableQuery = "IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users') BEGIN CREATE TABLE Users (Id INT PRIMARY KEY IDENTITY(1,1), Email NVARCHAR(255) NOT NULL UNIQUE, PasswordHash NVARCHAR(MAX) NOT NULL, FirstName NVARCHAR(100), LastName NVARCHAR(100), Role NVARCHAR(50) DEFAULT 'Admin', IsActive BIT DEFAULT 1, CreatedAt DATETIME DEFAULT GETDATE(), LastLoginAt DATETIME NULL); INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Role, IsActive, CreatedAt) VALUES ('superadmin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Super', 'Admin', 'SuperAdmin', 1, GETDATE()), ('admin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Admin', 'User', 'Admin', 1, GETDATE()); END"
    
    $SqlCommand = New-Object System.Data.SqlClient.SqlCommand($CreateTableQuery, $SqlConnection)
    $SqlCommand.ExecuteNonQuery()
    
    Write-Host "OK: Database tables created" -ForegroundColor Green
    $SqlConnection.Close()
} catch {
    Write-Host "Warning: Database setup - $_" -ForegroundColor Yellow
}
Write-Host ""

# Step 5: Summary
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "DEPLOYMENT COMPLETE!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Website: https://emis.runasp.net" -ForegroundColor Cyan
Write-Host ""
Write-Host "Test Credentials:" -ForegroundColor Cyan
Write-Host "SuperAdmin: superadmin@example.com / password123" -ForegroundColor Green
Write-Host "Admin: admin@example.com / password123" -ForegroundColor Green
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Cyan
Write-Host "1. Access https://emis.runasp.net" -ForegroundColor Green
Write-Host "2. Login with SuperAdmin account" -ForegroundColor Green
Write-Host "3. Change default passwords" -ForegroundColor Green
Write-Host ""

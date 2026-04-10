# ASD System - MonsterASP.NET Deployment Script
# This script automates the deployment process to MonsterASP.NET

param(
    [string]$FtpHost = "",
    [string]$FtpUsername = "",
    [string]$FtpPassword = "",
    [string]$SqlServer = "",
    [string]$SqlDatabase = "",
    [string]$SqlUsername = "",
    [string]$SqlPassword = "",
    [string]$RemoteAppPath = "/"
)

# Colors for output
$Green = "Green"
$Red = "Red"
$Yellow = "Yellow"
$Cyan = "Cyan"

Write-Host "========================================" -ForegroundColor $Cyan
Write-Host "ASD System - MonsterASP.NET Deployment" -ForegroundColor $Cyan
Write-Host "========================================" -ForegroundColor $Cyan
Write-Host ""

# Check if credentials are provided
if ([string]::IsNullOrEmpty($FtpHost)) {
    Write-Host "❌ Error: FTP credentials not provided" -ForegroundColor $Red
    Write-Host ""
    Write-Host "Usage:" -ForegroundColor $Yellow
    Write-Host ".\DEPLOY_TO_MONSTERASP.ps1 -FtpHost 'ftp.yourdomain.com' -FtpUsername 'username' -FtpPassword 'password' -SqlServer 'server' -SqlDatabase 'database' -SqlUsername 'sqluser' -SqlPassword 'sqlpass'" -ForegroundColor $Yellow
    Write-Host ""
    Write-Host "Example:" -ForegroundColor $Yellow
    Write-Host ".\DEPLOY_TO_MONSTERASP.ps1 -FtpHost 'ftp.example.com' -FtpUsername 'user123' -FtpPassword 'pass123' -SqlServer 'sql.example.com' -SqlDatabase 'EMIS_DB' -SqlUsername 'sa' -SqlPassword 'dbpass'" -ForegroundColor $Yellow
    exit 1
}

Write-Host "📋 Deployment Configuration:" -ForegroundColor $Cyan
Write-Host "FTP Host: $FtpHost" -ForegroundColor $Green
Write-Host "FTP Username: $FtpUsername" -ForegroundColor $Green
Write-Host "SQL Server: $SqlServer" -ForegroundColor $Green
Write-Host "SQL Database: $SqlDatabase" -ForegroundColor $Green
Write-Host "Remote App Path: $RemoteAppPath" -ForegroundColor $Green
Write-Host ""

# Step 1: Verify published files exist
Write-Host "Step 1: Verifying published files..." -ForegroundColor $Cyan
$PublishPath = "c:\Users\user\source\repos\ASD\ASD.Web\publish"
if (Test-Path $PublishPath) {
    $FileCount = (Get-ChildItem -Path $PublishPath -Recurse | Measure-Object).Count
    Write-Host "✅ Found $FileCount files in publish folder" -ForegroundColor $Green
} else {
    Write-Host "❌ Publish folder not found at $PublishPath" -ForegroundColor $Red
    Write-Host "Please run: dotnet publish -c Release -o ./publish" -ForegroundColor $Yellow
    exit 1
}
Write-Host ""

# Step 2: Connect to FTP and upload files
Write-Host "Step 2: Uploading files to MonsterASP.NET via FTP..." -ForegroundColor $Cyan
Write-Host "This may take several minutes..." -ForegroundColor $Yellow

try {
    # Create FTP credentials
    $SecurePassword = ConvertTo-SecureString $FtpPassword -AsPlainText -Force
    $FtpCredential = New-Object System.Management.Automation.PSCredential($FtpUsername, $SecurePassword)
    
    # Create FTP URI
    $FtpUri = "ftp://$FtpHost$RemoteAppPath"
    
    Write-Host "Connecting to: $FtpUri" -ForegroundColor $Cyan
    
    # Upload files using WebClient
    $WebClient = New-Object System.Net.WebClient
    $WebClient.Credentials = $FtpCredential
    
    $FileCount = 0
    Get-ChildItem -Path $PublishPath -Recurse -File | ForEach-Object {
        $RelativePath = $_.FullName.Substring($PublishPath.Length + 1)
        $RemotePath = "$FtpUri/$RelativePath".Replace('\', '/')
        
        try {
            Write-Host "Uploading: $RelativePath" -ForegroundColor $Green
            $WebClient.UploadFile($RemotePath, $_.FullName)
            $FileCount++
        } catch {
            Write-Host "⚠️ Warning uploading $RelativePath : $_" -ForegroundColor $Yellow
        }
    }
    
    Write-Host "✅ Uploaded $FileCount files successfully" -ForegroundColor $Green
} catch {
    Write-Host "❌ FTP upload failed: $_" -ForegroundColor $Red
    Write-Host "Please upload files manually using FileZilla or Windows Explorer" -ForegroundColor $Yellow
    exit 1
}
Write-Host ""

# Step 3: Update appsettings.Production.json
Write-Host "Step 3: Creating appsettings.Production.json..." -ForegroundColor $Cyan

$ConnectionString = "Server=$SqlServer;Database=$SqlDatabase;User Id=$SqlUsername;Password=$SqlPassword;TrustServerCertificate=true;"
$AppSettings = @{
    ConnectionStrings = @{
        DefaultConnection = $ConnectionString
    }
    Logging = @{
        LogLevel = @{
            Default = "Warning"
            "Microsoft.AspNetCore" = "Warning"
        }
    }
    AllowedHosts = "*"
} | ConvertTo-Json

$AppSettingsPath = "$PublishPath\appsettings.Production.json"
$AppSettings | Set-Content -Path $AppSettingsPath -Encoding UTF8

Write-Host "✅ Created appsettings.Production.json" -ForegroundColor $Green
Write-Host ""

# Step 4: Create database and tables
Write-Host "Step 4: Setting up database..." -ForegroundColor $Cyan

try {
    $SqlConnection = New-Object System.Data.SqlClient.SqlConnection
    $SqlConnection.ConnectionString = "Server=$SqlServer;User Id=$SqlUsername;Password=$SqlPassword;TrustServerCertificate=true;"
    $SqlConnection.Open()
    
    # Create database if it doesn't exist
    $CreateDbQuery = "IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '$SqlDatabase') CREATE DATABASE [$SqlDatabase]"
    $SqlCommand = New-Object System.Data.SqlClient.SqlCommand($CreateDbQuery, $SqlConnection)
    $SqlCommand.ExecuteNonQuery()
    
    Write-Host "✅ Database '$SqlDatabase' ready" -ForegroundColor $Green
    
    $SqlConnection.Close()
    
    # Connect to the database and create tables
    $SqlConnection = New-Object System.Data.SqlClient.SqlConnection
    $SqlConnection.ConnectionString = "Server=$SqlServer;Database=$SqlDatabase;User Id=$SqlUsername;Password=$SqlPassword;TrustServerCertificate=true;"
    $SqlConnection.Open()
    
    # Create Users table
    $CreateTableQuery = @"
    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
    BEGIN
        CREATE TABLE Users (
            Id INT PRIMARY KEY IDENTITY(1,1),
            Email NVARCHAR(255) NOT NULL UNIQUE,
            PasswordHash NVARCHAR(MAX) NOT NULL,
            FirstName NVARCHAR(100),
            LastName NVARCHAR(100),
            Role NVARCHAR(50) DEFAULT 'Admin',
            IsActive BIT DEFAULT 1,
            CreatedAt DATETIME DEFAULT GETDATE(),
            LastLoginAt DATETIME NULL
        );
        
        INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Role, IsActive, CreatedAt)
        VALUES 
        ('superadmin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Super', 'Admin', 'SuperAdmin', 1, GETDATE()),
        ('admin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Admin', 'User', 'Admin', 1, GETDATE());
    END
"@
    
    $SqlCommand = New-Object System.Data.SqlClient.SqlCommand($CreateTableQuery, $SqlConnection)
    $SqlCommand.ExecuteNonQuery()
    
    Write-Host "✅ Users table created with default accounts" -ForegroundColor $Green
    
    $SqlConnection.Close()
} catch {
    Write-Host "⚠️ Warning: Database setup failed: $_" -ForegroundColor $Yellow
    Write-Host "You may need to create the database manually" -ForegroundColor $Yellow
}
Write-Host ""

# Step 5: Summary
Write-Host "========================================" -ForegroundColor $Cyan
Write-Host "✅ Deployment Complete!" -ForegroundColor $Green
Write-Host "========================================" -ForegroundColor $Cyan
Write-Host ""
Write-Host "📋 Next Steps:" -ForegroundColor $Cyan
Write-Host "1. Log in to MonsterASP.NET control panel" -ForegroundColor $Green
Write-Host "2. Create ASP.NET Core application (.NET 9.0)" -ForegroundColor $Green
Write-Host "3. Set physical path to your application folder" -ForegroundColor $Green
Write-Host "4. Create application pool (.NET 9.0)" -ForegroundColor $Green
Write-Host "5. Configure SSL certificate and domain binding" -ForegroundColor $Green
Write-Host ""
Write-Host "🔑 Test Credentials:" -ForegroundColor $Cyan
Write-Host "SuperAdmin: superadmin@example.com / password123" -ForegroundColor $Green
Write-Host "Admin: admin@example.com / password123" -ForegroundColor $Green
Write-Host ""
Write-Host "⚠️ Important: Change these passwords immediately after first login!" -ForegroundColor $Yellow
Write-Host ""
Write-Host "🌐 Access your application at: https://yourdomain.com" -ForegroundColor $Cyan
Write-Host ""

# MonsterASP.NET Database Migration Guide

## Overview
Your ASD application is now configured to use MonsterASP.NET's online SQL Server database instead of your local EMIS_DB.

## Database Connection Details
- **Server**: db35293.databaseasp.net
- **Port**: 1433
- **Database**: db35293
- **Username**: db35293
- **Password**: Jm9-b+F5_8kQ

## Configuration Files Updated
1. ✅ `appsettings.json` - Updated with MonsterASP.NET connection string
2. ✅ `appsettings.Production.json` - Created for production deployment

## Step-by-Step Migration Process

### Step 1: Run Entity Framework Migrations
This will create all database tables on MonsterASP.NET:

```powershell
cd c:\Users\user\source\repos\ASD\ASD
dotnet ef database update
```

This command will:
- Connect to MonsterASP.NET database using the connection string in appsettings.json
- Create all tables (Employees, Departments, Users, AttendanceRecords, LeaveRequests, Payrolls, Budgets, Transactions, Cashiers, etc.)
- Set up all relationships and constraints

### Step 2: Migrate Your Data (Optional)
If you want to keep your existing data from the local database:

**Option A: Using SQL Server Management Studio**
1. Open SQL Server Management Studio
2. Connect to your local database: `LAPTOP-L8C0LUB2\SQLEXPRESS01`
3. Right-click EMIS_DB → Tasks → Generate Scripts
4. Select all tables and generate INSERT statements
5. Copy the generated script
6. Connect to MonsterASP.NET: `db35293.databaseasp.net,1433`
7. Paste and execute the INSERT statements

**Option B: Using BCP (Bulk Copy Program)**
```powershell
# Export from local database
bcp EMIS_DB.dbo.Employees out "C:\Users\user\source\repos\ASD\employees.bcp" -S "LAPTOP-L8C0LUB2\SQLEXPRESS01" -T -n

# Import to MonsterASP.NET
bcp db35293.dbo.Employees in "C:\Users\user\source\repos\ASD\employees.bcp" -S "db35293.databaseasp.net,1433" -U db35293 -P "Jm9-b+F5_8kQ" -n
```

### Step 3: Test Connection
Run your application locally to verify it connects to MonsterASP.NET:

```powershell
cd c:\Users\user\source\repos\ASD\ASD
dotnet run
```

Check the console output for any connection errors. You should see:
- Application starting
- Database connection successful
- No connection timeout errors

### Step 4: Deploy to MonsterASP.NET
Once testing is complete:

1. Build the application:
```powershell
dotnet build -c Release
```

2. Publish to MonsterASP.NET using their deployment method (FTP, Git, or their deployment tool)

3. Update the web.config or deployment settings to use `appsettings.Production.json`

## Troubleshooting

### Connection Timeout
If you get "Connection timeout" error:
- Verify the server address: `db35293.databaseasp.net`
- Check the port: 1433
- Verify credentials are correct
- Ensure your firewall allows outbound connections to port 1433

### Authentication Failed
If you get "Login failed" error:
- Verify username: `db35293`
- Verify password: `Jm9-b+F5_8kQ`
- Check that the database exists on MonsterASP.NET

### Tables Not Created
If tables don't exist after running migrations:
1. Verify the connection string is correct
2. Run: `dotnet ef database update --verbose` to see detailed output
3. Check MonsterASP.NET control panel to confirm database exists

## Important Notes

⚠️ **Security**: The connection string contains your database password. In production:
- Store the password in Azure Key Vault or environment variables
- Never commit the password to version control
- Use different credentials for different environments

✅ **Backup**: Before migrating, backup your local EMIS_DB:
```powershell
# Backup local database
sqlcmd -S "LAPTOP-L8C0LUB2\SQLEXPRESS01" -d EMIS_DB -Q "BACKUP DATABASE EMIS_DB TO DISK = 'C:\Users\user\source\repos\ASD\EMIS_DB_Backup.bak'"
```

## Files Created/Modified

- ✅ `appsettings.json` - Connection string updated
- ✅ `appsettings.Production.json` - Created for production
- ✅ `MIGRATE_TO_MONSTERASP.sql` - Data export script
- ✅ `EXPORT_DATA.sql` - Data query script

## Next Steps

1. Run `dotnet ef database update` to create tables
2. Test the application locally
3. Migrate your data (if needed)
4. Deploy to MonsterASP.NET
5. Update DNS/domain settings to point to MonsterASP.NET

## Support

For MonsterASP.NET support:
- Visit: https://www.monsterasp.net
- Check their control panel for database status
- Review connection logs in their dashboard

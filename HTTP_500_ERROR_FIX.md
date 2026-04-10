# HTTP 500 Error - Troubleshooting Guide

## Issue
Application is running but returning HTTP 500 error: "127.0.0.1 is currently unable to handle this request"

## Common Causes

### 1. Database Connection String Issue
**Symptoms**: Application starts but can't connect to database
**Solution**:
1. Verify `appsettings.Production.json` connection string
2. Check database credentials are correct
3. Ensure database is accessible from web server

**Connection String Format**:
```
Server=db35293.databaseasp.net;Database=db35293;User Id=db35293;Password=YOUR_PASSWORD;TrustServerCertificate=true;
```

### 2. Missing Configuration File
**Symptoms**: Application can't find configuration
**Solution**:
1. Verify `appsettings.json` is uploaded
2. Verify `appsettings.Production.json` is uploaded
3. Check file permissions

### 3. Missing Dependencies
**Symptoms**: Application starts but can't load assemblies
**Solution**:
1. Verify all DLL files are uploaded
2. Check bin folder contents
3. Ensure .NET 9.0 runtime is installed on server

### 4. Application Pool Configuration
**Symptoms**: Application pool crashes or doesn't start
**Solution**:
1. Verify application pool is set to .NET 9.0
2. Check application pool identity has correct permissions
3. Restart application pool

### 5. Unhandled Exception in Code
**Symptoms**: Application starts but crashes on first request
**Solution**:
1. Check application logs in MonsterASP.NET
2. Look for specific error messages
3. Review Program.cs configuration

## Quick Diagnostic Steps

### Step 1: Check Application Logs
1. Go to MonsterASP.NET control panel
2. Websites → emis.runasp.net
3. Look for error logs or event viewer
4. Check for specific error messages

### Step 2: Verify Configuration
1. Go to file manager
2. Check if `appsettings.Production.json` exists
3. Verify connection string is correct
4. Check database credentials

### Step 3: Restart Application Pool
1. Go to MonsterASP.NET control panel
2. Websites → emis.runasp.net
3. Click "Restart" button
4. Wait 2-3 minutes
5. Try accessing again

### Step 4: Check Database Connection
1. Test connection to db35293.databaseasp.net
2. Verify username and password
3. Ensure Users table exists
4. Check firewall allows connection

## Most Likely Issue

**Database Connection String** - The most common cause of HTTP 500 errors is an incorrect or missing database connection string in `appsettings.Production.json`.

**Verify**:
- Server: db35293.databaseasp.net
- Database: db35293
- Username: db35293
- Password: (the one you created)

## Next Steps

1. Check MonsterASP.NET logs for specific error
2. Verify `appsettings.Production.json` connection string
3. Restart application pool
4. Wait 2-3 minutes
5. Try accessing again

If error persists, contact MonsterASP.NET support with:
- Website name: emis.runasp.net
- Error message from logs
- Connection string being used
- Steps already tried

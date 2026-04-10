# Fix for HTTP 500 Error

## Issue
Application was returning HTTP 500 error due to missing `appsettings.Production.json` configuration file.

## Solution Applied
Created `appsettings.Production.json` with correct database connection string and republished the application.

## Files Updated
- ✅ Created: `ASD.Web/appsettings.Production.json`
- ✅ Republished: Application with new configuration

## What to Do Now

### Step 1: Upload Updated Files to MonsterASP.NET

1. Go to MonsterASP.NET file manager
2. Navigate to: emis.runasp.net → Files
3. Delete the old files (or backup first)
4. Upload all files from: `c:\Users\user\source\repos\ASD\ASD.Web\publish\`

**Key files to upload:**
- `appsettings.Production.json` (NEW - with correct connection string)
- `ASD.Web.exe`
- All `.dll` files
- `wwwroot/` folder
- Other configuration files

### Step 2: Restart Application Pool

1. Go to MonsterASP.NET control panel
2. Websites → emis.runasp.net
3. Click **"Restart"** button
4. Wait 2-3 minutes for application to start

### Step 3: Test Application

1. Access: https://emis.runasp.net
2. Should see ASD System login page
3. Login with: superadmin@example.com / password123

## Database Connection String

The new configuration includes:
```
Server=db35293.databaseasp.net
Database=db35293
User Id=db35293
Password=Jm97bH5
TrustServerCertificate=true
```

This matches your MonsterASP.NET database credentials.

## Expected Result

After uploading and restarting:
- ✅ Application loads without HTTP 500 error
- ✅ Login page displays
- ✅ Can login with test credentials
- ✅ Dashboard loads successfully

## If Still Getting Error

1. Check MonsterASP.NET logs for specific error
2. Verify database connection is working
3. Ensure all files are uploaded
4. Contact MonsterASP.NET support if needed

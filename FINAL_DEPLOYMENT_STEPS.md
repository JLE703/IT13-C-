# Final Deployment Steps - ASD System on MonsterASP.NET

## ✅ What's Complete

- ✅ Website created: **emis.runasp.net**
- ✅ SQL Server database created: **db35293**
- ✅ Application published and ready
- ✅ Configuration file prepared

## 📋 Remaining Steps

### Step 1: Upload Application Files

1. Log in to MonsterASP.NET control panel
2. Go to **Websites** → **emis.runasp.net**
3. Click **"Files"** in the left menu
4. Navigate to the **www.root** folder
5. Upload all files from: `c:\Users\user\source\repos\ASD\ASD.Web\publish\`

**Files to upload:**
- All `.dll` files (assemblies)
- `ASD.Web.exe` (application executable)
- `appsettings.json` and `appsettings.Production.json`
- `wwwroot/` folder (CSS, JavaScript, images)
- `web.config` (if present)

**Recommended:** Use the MonsterASP.NET file manager's "Upload Folder" feature to upload the entire publish folder at once.

### Step 2: Create Database Tables

1. Go to **Databases** in MonsterASP.NET
2. Click on your database: **db35293**
3. Click **"SQL Management"** or **"Query Tool"**
4. Run this SQL script:

```sql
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
```

### Step 3: Configure Application

1. Go to **Websites** → **emis.runasp.net**
2. Click **"Overview"**
3. Verify:
   - **Status**: Enabled (green)
   - **Application Type**: ASP.NET Core
   - **.NET Framework**: .NET 9.0
   - **Physical Path**: Points to your application folder

### Step 4: Test Your Application

1. Open browser and go to: **https://emis.runasp.net**
2. You should see the ASD System login page
3. Login with:
   - **Email**: superadmin@example.com
   - **Password**: password123
4. Verify dashboard loads and features work

## 🔑 Your Credentials

**Website:**
- Domain: emis.runasp.net
- FTP Host: eis46913.runasp.net
- FTP Username: eis46913

**Database:**
- Server: db35293.databaseasp.net
- Database: db35293
- Username: db35293
- Port: 1433

**Test Accounts:**
- SuperAdmin: superadmin@example.com / password123
- Admin: admin@example.com / password123

## ⚠️ Important

1. **Change default passwords** immediately after first login
2. **Enable HTTPS** in MonsterASP.NET settings
3. **Configure domain binding** if using custom domain
4. **Set up backups** for your database

## 🎯 Summary

Your ASD System is ready to deploy! Follow the steps above to:
1. Upload application files via MonsterASP.NET file manager
2. Create database tables via SQL management
3. Test the application

Once complete, your application will be live at **https://emis.runasp.net**!

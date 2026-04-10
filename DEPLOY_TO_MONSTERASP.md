# Deploy ASD.Web to MonsterASP.NET - Step-by-Step Guide

## 📋 Overview

Your ASD.Web application is ready for deployment to MonsterASP.NET. This guide walks you through the complete deployment process.

**Your MonsterASP.NET Account Details:**
- Website: `emis.runasp.net`
- FTP Host: `eis46913.runasp.net`
- FTP Username: `eis46913`
- Database Server: `db35293.databaseasp.net:1433`
- Database Name: `db35293`
- Database Username: `db35293`

---

## Step 1: Prepare Your Local Files

✅ **Already Done:**
- ASD.Web project built in Release mode
- Application published to: `c:\Users\user\source\repos\ASD\ASD.Web\publish\`
- Configuration files created:
  - `appsettings.json` (base configuration)
  - `appsettings.Production.json` (MonsterASP.NET configuration)

---

## Step 2: Update Database Connection String

1. Open the published `appsettings.Production.json`:
   - Location: `c:\Users\user\source\repos\ASD\ASD.Web\publish\appsettings.Production.json`

2. Replace `YOUR_PASSWORD_HERE` with your actual MonsterASP.NET database password

3. The connection string should look like:
   ```
   Server=db35293.databaseasp.net,1433;Database=db35293;User Id=db35293;Password=YOUR_ACTUAL_PASSWORD;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
   ```

---

## Step 3: Upload Files to MonsterASP.NET via FTP

### Option A: Using Windows File Explorer (Easiest)

1. **Open File Explorer**
   - Press `Win + E`

2. **Connect to FTP**
   - Type in address bar: `ftp://eis46913.runasp.net`
   - Press Enter
   - When prompted, enter:
     - Username: `eis46913`
     - Password: (your MonsterASP.NET password)

3. **Navigate to www.root folder**
   - Double-click the `www.root` folder

4. **Upload Published Files**
   - Open another File Explorer window
   - Navigate to: `c:\Users\user\source\repos\ASD\ASD.Web\publish\`
   - Select all files and folders (Ctrl+A)
   - Drag and drop to the FTP window
   - Wait for upload to complete (may take 2-5 minutes)

### Option B: Using FTP Client (FileZilla)

1. **Download FileZilla** (if not installed)
   - https://filezilla-project.org/

2. **Connect to MonsterASP.NET**
   - Host: `eis46913.runasp.net`
   - Username: `eis46913`
   - Password: (your password)
   - Port: 21
   - Click "Quickconnect"

3. **Navigate to www.root**
   - In Remote site panel, double-click `www.root`

4. **Upload Files**
   - In Local site panel, navigate to: `c:\Users\user\source\repos\ASD\ASD.Web\publish\`
   - Select all files
   - Right-click → Upload
   - Wait for completion

### Option C: Using MonsterASP.NET Control Panel

1. **Log in to MonsterASP.NET**
   - https://www.monsterasp.net/

2. **Go to Websites**
   - Click "Websites" in left menu

3. **Select emis.runasp.net**
   - Find and click your website

4. **Click "Files"**
   - Opens file manager

5. **Navigate to www.root**
   - Double-click `www.root` folder

6. **Upload Files**
   - Click "Upload" button
   - Select all files from `c:\Users\user\source\repos\ASD\ASD.Web\publish\`
   - Click "Upload"

---

## Step 4: Create Database Tables

1. **Log in to MonsterASP.NET Control Panel**

2. **Go to Databases**
   - Click "Databases" in left menu

3. **Select db35293**
   - Click on your database

4. **Open Query Tool or SQL Management**
   - Look for "Query Tool" or "SQL Management" button

5. **Run Database Setup Script**
   - Copy and paste the SQL script below
   - Click "Execute"

```sql
-- Create Users table for authentication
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
    
    -- Insert default admin accounts
    INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Role, IsActive, CreatedAt)
    VALUES 
    ('superadmin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Super', 'Admin', 'SuperAdmin', 1, GETDATE()),
    ('admin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Admin', 'User', 'Admin', 1, GETDATE());
END
```

**Note:** The password hash above is for password: `password123`

---

## Step 5: Configure Application in MonsterASP.NET

1. **Go to Websites**
   - Click "Websites" in MonsterASP.NET control panel

2. **Select emis.runasp.net**

3. **Click "Overview"**
   - Verify:
     - Status: **Enabled** (green)
     - Application Type: **ASP.NET Core**
     - .NET Framework: **.NET 9.0**
     - Physical Path: Points to your application folder

4. **Set Environment Variable (Important!)**
   - Go to "Environment Variables" or "Configuration"
   - Add: `ASPNETCORE_ENVIRONMENT` = `Production`
   - This ensures your app uses `appsettings.Production.json`

5. **Restart Application**
   - Click "Restart" button

---

## Step 6: Test Your Application

1. **Open Browser**
   - Go to: `https://emis.runasp.net`

2. **You should see:**
   - ASD System login page
   - Professional dark theme UI
   - Login form

3. **Test Login**
   - Email: `superadmin@example.com`
   - Password: `password123`
   - Click "Login"

4. **Verify Dashboard**
   - Should see admin dashboard
   - Charts and statistics
   - Navigation menu

---

## Step 7: Troubleshooting

### Application shows blank page or error

**Solution:**
1. Check if files were uploaded correctly
   - Go to MonsterASP.NET Files manager
   - Verify `ASD.Web.dll` exists in www.root
   - Verify `appsettings.Production.json` exists

2. Check application logs
   - MonsterASP.NET → Websites → emis.runasp.net → Logs
   - Look for error messages

3. Restart application
   - MonsterASP.NET → Websites → emis.runasp.net → Restart

### Database connection error

**Solution:**
1. Verify connection string in `appsettings.Production.json`
   - Check server name: `db35293.databaseasp.net`
   - Check database name: `db35293`
   - Check username: `db35293`
   - Check password is correct

2. Verify database tables exist
   - MonsterASP.NET → Databases → db35293 → Query Tool
   - Run: `SELECT * FROM Users`
   - Should return 2 rows (superadmin and admin)

3. Test connection from local machine
   - Open SQL Server Management Studio
   - Connect to: `db35293.databaseasp.net,1433`
   - Database: `db35293`
   - Username: `db35293`
   - If it connects, database is accessible

### Login fails

**Solution:**
1. Verify users exist in database
   - MonsterASP.NET → Databases → db35293 → Query Tool
   - Run: `SELECT Email, Role FROM Users`
   - Should show superadmin and admin accounts

2. Verify password hash
   - Default password: `password123`
   - Hash: `n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=`

3. Check application logs for authentication errors

---

## Step 8: Post-Deployment Configuration

### Change Default Passwords (IMPORTANT!)

1. **Log in as superadmin**
   - Email: `superadmin@example.com`
   - Password: `password123`

2. **Go to Settings** (if available)
   - Change password to something secure

3. **Create your own admin account**
   - Add new user with strong password
   - Set role to Admin

4. **Disable default accounts** (optional)
   - Delete or deactivate superadmin and admin accounts

### Enable HTTPS

1. **MonsterASP.NET Control Panel**
   - Go to Websites → emis.runasp.net
   - Look for "SSL Certificate" section
   - Enable HTTPS
   - MonsterASP.NET provides free SSL certificates

### Set Up Backups

1. **MonsterASP.NET Control Panel**
   - Go to Databases → db35293
   - Look for "Backup" option
   - Set up automatic daily backups

---

## 📊 Files Uploaded

The following files are in your publish folder and will be uploaded:

**Core Application:**
- `ASD.Web.dll` - Main application assembly
- `ASD.Web.exe` - Application executable
- `ASD.Web.deps.json` - Dependencies
- `ASD.Web.runtimeconfig.json` - Runtime configuration

**Configuration:**
- `appsettings.json` - Base configuration
- `appsettings.Production.json` - Production configuration (MonsterASP.NET)
- `web.config` - IIS configuration

**Static Assets:**
- `wwwroot/` folder - CSS, JavaScript, images
- `css/` - Stylesheets
- `js/` - JavaScript files
- `lib/` - Third-party libraries

**Other:**
- All required .NET assemblies
- Blazor runtime files

---

## 🔑 Important Credentials

**Website Access:**
- URL: `https://emis.runasp.net`
- FTP: `ftp://eis46913.runasp.net`

**Database Access:**
- Server: `db35293.databaseasp.net:1433`
- Database: `db35293`
- Username: `db35293`
- Password: (your MonsterASP.NET password)

**Default Login:**
- Email: `superadmin@example.com`
- Password: `password123`

---

## ✅ Deployment Checklist

- [ ] Update connection string in `appsettings.Production.json`
- [ ] Upload all files to MonsterASP.NET via FTP
- [ ] Create database tables using SQL script
- [ ] Set `ASPNETCORE_ENVIRONMENT` to `Production`
- [ ] Restart application
- [ ] Test login at `https://emis.runasp.net`
- [ ] Verify dashboard loads
- [ ] Change default passwords
- [ ] Enable HTTPS
- [ ] Set up database backups

---

## 🎯 Next Steps

1. **Immediate:** Follow steps 1-6 above to deploy
2. **After Deployment:** Change default passwords and configure backups
3. **Optional:** Set up custom domain if you have one
4. **Optional:** Configure email notifications for backups

---

## 📞 Support

If you encounter issues:
1. Check the troubleshooting section above
2. Review MonsterASP.NET logs
3. Verify all files were uploaded correctly
4. Ensure connection string is correct
5. Check database tables exist

Your application is ready to deploy! Follow the steps above to get it live on MonsterASP.NET.


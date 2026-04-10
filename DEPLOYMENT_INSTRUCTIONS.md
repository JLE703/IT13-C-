# ASD System - MonsterASP.NET Deployment Instructions

## ✅ Application Published Successfully

Your ASP.NET Core Blazor Web App has been published and is ready for deployment.

**Published Files Location**: `c:\Users\user\source\repos\ASD\ASD.Web\publish\`

---

## 🚀 Quick Deployment Steps

### Step 1: Gather Your MonsterASP.NET Credentials

You'll need:
- **FTP Host**: `ftp.yourdomain.com` (or provided by MonsterASP.NET)
- **FTP Username**: Your FTP username
- **FTP Password**: Your FTP password
- **SQL Server Address**: Provided by MonsterASP.NET
- **Database Name**: Name of your SQL database
- **Database Username**: SQL Server username
- **Database Password**: SQL Server password

### Step 2: Upload Files via FTP

**Using Windows File Explorer:**

1. Open File Explorer
2. Type in address bar: `ftp://ftp.yourdomain.com`
3. Enter FTP credentials when prompted
4. Navigate to the application folder (usually `wwwroot` or `public_html`)
5. Copy all files from `c:\Users\user\source\repos\ASD\ASD.Web\publish\` to the FTP folder
6. Wait for upload to complete

**Using FTP Client (FileZilla, WinSCP, etc.):**

1. Open your FTP client
2. Create new connection:
   - Host: `ftp.yourdomain.com`
   - Username: Your FTP username
   - Password: Your FTP password
   - Port: 21
3. Connect
4. Navigate to application folder
5. Drag and drop files from `publish` folder to FTP location

### Step 3: Configure in MonsterASP.NET Control Panel

1. **Log in** to MonsterASP.NET control panel
2. **Create Application**:
   - Go to Applications → Add New Application
   - Name: `ASD System`
   - Type: ASP.NET Core
   - Framework: .NET 9.0
   - Physical Path: `/` (root) or your application folder
3. **Create Application Pool**:
   - Go to Application Pools → New
   - Name: `ASD-AppPool`
   - Runtime: .NET 9.0
   - Pipeline Mode: Integrated
4. **Create Database**:
   - Go to Databases → SQL Server
   - Create new database
   - Note the connection details

### Step 4: Update Configuration File

**Edit `appsettings.Production.json` on the server:**

1. Connect via FTP
2. Find `appsettings.Production.json` in the root folder
3. Edit and update connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SQL_SERVER;Database=YOUR_DATABASE;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**Replace:**
- `YOUR_SQL_SERVER` - SQL Server address from MonsterASP.NET
- `YOUR_DATABASE` - Database name you created
- `YOUR_USERNAME` - Database username
- `YOUR_PASSWORD` - Database password

### Step 5: Run Database Migrations

**Option A: Using SQL Management Studio**

1. Connect to your SQL Server using MonsterASP.NET credentials
2. Run this SQL script to create tables:

```sql
-- Create Users table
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

-- Insert default users
INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Role, IsActive, CreatedAt)
VALUES 
('superadmin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Super', 'Admin', 'SuperAdmin', 1, GETDATE()),
('admin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Admin', 'User', 'Admin', 1, GETDATE());
```

**Option B: Using Entity Framework Migrations**

If you have access to command line on the server:
```bash
dotnet ef database update
```

### Step 6: Test Your Deployment

1. **Access your application**: `https://yourdomain.com`
2. **Login with test account**:
   - Email: `superadmin@example.com`
   - Password: `password123`
3. **Verify features**:
   - Dashboard loads
   - Navigation works
   - Can view data

---

## 🔑 Test Credentials

After deployment, use these accounts to test:

| Account | Email | Password | Role | Access |
|---------|-------|----------|------|--------|
| SuperAdmin | superadmin@example.com | password123 | SuperAdmin | Full CRUD |
| Admin | admin@example.com | password123 | Admin | Read-Only |

**⚠️ IMPORTANT**: Change these passwords immediately after first login!

---

## 🛠️ Troubleshooting

### Application Shows 404 Error

**Solution:**
1. Verify all files were uploaded
2. Check application pool is running
3. Verify physical path is correct
4. Check file permissions (should be readable)

### Database Connection Error

**Solution:**
1. Verify connection string in `appsettings.Production.json`
2. Test connection using SQL Server Management Studio
3. Ensure firewall allows SQL Server connection
4. Check username and password are correct

### Login Not Working

**Solution:**
1. Verify users exist in database (run SQL script above)
2. Check password hashes match
3. Ensure authentication service is configured
4. Clear browser cache and cookies

### Static Files (CSS/JS) Not Loading

**Solution:**
1. Verify `wwwroot` folder is uploaded
2. Check file permissions on `wwwroot`
3. Ensure application is serving static files
4. Check browser console for 404 errors

### Application Pool Crashes

**Solution:**
1. Check application pool settings (.NET 9.0)
2. Review error logs in MonsterASP.NET control panel
3. Verify database connection is working
4. Check system requirements are met

---

## 📋 Deployment Checklist

- [ ] Downloaded published files from `ASD.Web\publish\`
- [ ] Obtained MonsterASP.NET FTP credentials
- [ ] Uploaded all files via FTP
- [ ] Created application in MonsterASP.NET control panel
- [ ] Created application pool (.NET 9.0)
- [ ] Created SQL Server database
- [ ] Updated `appsettings.Production.json` with connection string
- [ ] Created Users table and inserted default users
- [ ] Set up SSL certificate and domain binding
- [ ] Tested login with SuperAdmin account
- [ ] Verified dashboard loads
- [ ] Changed default passwords
- [ ] Set up automated backups

---

## 🔒 Security Checklist

- [ ] Changed default SuperAdmin password
- [ ] Changed default Admin password
- [ ] Enabled HTTPS/SSL
- [ ] Configured firewall rules
- [ ] Set up automated database backups
- [ ] Configured application logging
- [ ] Set up monitoring and alerts
- [ ] Reviewed security headers

---

## 📞 Support

**For MonsterASP.NET Issues:**
- Contact MonsterASP.NET support
- Check their control panel documentation
- Review their knowledge base

**For Application Issues:**
- Check application logs in MonsterASP.NET
- Verify database connection
- Review configuration files
- Check browser console for errors

---

## ✨ Next Steps After Deployment

1. **Change Default Passwords**
   - Login as SuperAdmin
   - Change password immediately
   - Change Admin password

2. **Configure Additional Users**
   - Create additional admin accounts
   - Set up department managers
   - Configure employee accounts

3. **Set Up Backups**
   - Enable automated database backups
   - Test backup restoration
   - Document backup procedures

4. **Monitor Application**
   - Check logs regularly
   - Monitor performance
   - Track user activity

5. **Maintain Application**
   - Keep .NET updated
   - Update NuGet packages
   - Monitor security updates

---

## 📚 Additional Resources

- **Published Files**: `c:\Users\user\source\repos\ASD\ASD.Web\publish\`
- **Deployment Guide**: `MONSTERASP_WEB_DEPLOYMENT.md`
- **Configuration Guide**: `MONSTERASP_DEPLOYMENT_GUIDE.md`

---

## 🎉 You're Ready!

Your ASD System is ready to deploy to MonsterASP.NET. Follow the steps above to get your application live!

If you need any assistance, refer to the troubleshooting section or contact MonsterASP.NET support.

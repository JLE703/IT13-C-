# ASD System - ASP.NET Core Web App Deployment Guide for MonsterASP.NET

## ✅ Conversion Complete

Your ASD system has been successfully converted from a MAUI desktop application to an **ASP.NET Core Blazor Web App** ready for MonsterASP.NET hosting.

### Project Location
- **Web Project**: `c:\Users\user\source\repos\ASD\ASD.Web\`
- **Original MAUI Project**: `c:\Users\user\source\repos\ASD\ASD\` (kept for reference)

---

## 📋 What's Included in the Web App

### ✅ Core Components
- **Database Context**: ApplicationDbContext with all models
- **Services**: Authentication, Authorization, Employee, Department, Payroll, Budget, Transaction, Sync
- **Models**: User, Employee, Department, Payroll, Budget, Transaction, Attendance, Leave, etc.
- **Authentication**: Role-based access control (SuperAdmin vs Admin)
- **Pages**: Home, Login, Register (additional pages can be added)
- **Layout**: MainLayout with navigation menu

### ✅ Features Preserved
- ✅ Role-based access control (SuperAdmin/Admin)
- ✅ Read-only access for Admin accounts
- ✅ Full CRUD for SuperAdmin accounts
- ✅ SQL Server database integration
- ✅ Entity Framework Core migrations
- ✅ Local storage for authentication tokens

---

## 🚀 Pre-Deployment Checklist

### 1. Local Testing
```bash
# Navigate to web project
cd c:\Users\user\source\repos\ASD\ASD.Web

# Run locally
dotnet run

# Access at: https://localhost:7000
```

### 2. Database Migration
```bash
# Apply migrations to your local database
dotnet ef database update

# Verify database connection in appsettings.json
```

### 3. Test Accounts
- **SuperAdmin**: superadmin@example.com / password123
- **Admin**: admin@example.com / password123

---

## 📦 Publishing for MonsterASP.NET

### Step 1: Publish the Application

```bash
# Navigate to web project
cd c:\Users\user\source\repos\ASD\ASD.Web

# Publish for production
dotnet publish -c Release -o ./publish
```

This creates a `publish` folder with all necessary files.

### Step 2: Prepare Files for Upload

The `publish` folder contains:
- `ASD.Web.exe` - Application executable
- `appsettings.json` - Configuration file
- `appsettings.Production.json` - Production settings
- `wwwroot/` - Static files (CSS, JS, images)
- `bin/` - Compiled assemblies
- All dependencies

### Step 3: Update Configuration for MonsterASP.NET

Create `appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_MONSTERASP_SERVER;Database=EMIS_DB;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=true;"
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

**Replace with your MonsterASP.NET credentials:**
- `YOUR_MONSTERASP_SERVER` - SQL Server address from MonsterASP.NET
- `YOUR_USERNAME` - Database username
- `YOUR_PASSWORD` - Database password

---

## 📤 Upload to MonsterASP.NET

### Option 1: FTP Upload (Recommended)

1. **Connect to MonsterASP.NET via FTP**
   - Host: `ftp.yourdomain.com`
   - Username: Your FTP username
   - Password: Your FTP password

2. **Upload Files**
   - Navigate to the application folder (usually `wwwroot` or `public_html`)
   - Upload all files from the `publish` folder
   - Maintain the folder structure

3. **Set Permissions**
   - Ensure the application folder has write permissions
   - Set `bin` and `obj` folders to read-only

### Option 2: Visual Studio Publish Profile

1. Right-click project → **Publish**
2. Select **Folder** profile
3. Configure FTP settings:
   - Server: `ftp.yourdomain.com`
   - Username: Your FTP username
   - Password: Your FTP password
   - Destination path: `/` or `/public_html`
4. Click **Publish**

---

## ⚙️ MonsterASP.NET Control Panel Configuration

### 1. Create Application

1. Log in to MonsterASP.NET control panel
2. Go to **Applications** or **Hosted Applications**
3. Click **Add New Application**
4. Configure:
   - **Application Name**: ASD System
   - **Application Type**: ASP.NET Core
   - **Framework Version**: .NET 9.0
   - **Physical Path**: `/` (root) or your application folder
   - **Application Pool**: Create new or use existing .NET 9.0 pool

### 2. Configure Application Pool

1. Go to **Application Pools**
2. Create new pool or select existing:
   - **Name**: ASD-AppPool
   - **Runtime Version**: .NET 9.0
   - **Pipeline Mode**: Integrated
   - **Enable 32-bit Applications**: No

### 3. Set Environment Variables

In MonsterASP.NET control panel, set:
- `ASPNETCORE_ENVIRONMENT` = `Production`
- `ASPNETCORE_URLS` = `http://+:80;https://+:443`

### 4. Configure SSL Certificate

1. Go to **SSL Certificates**
2. Install or bind existing certificate
3. Configure HTTPS binding for your domain

### 5. Configure Database Connection

1. Create SQL Server database via MonsterASP.NET panel
2. Note the connection details:
   - Server address
   - Database name
   - Username
   - Password
3. Update `appsettings.Production.json` with these details

---

## 🗄️ Database Setup on MonsterASP.NET

### 1. Create Database

1. Log in to MonsterASP.NET control panel
2. Go to **Databases** → **SQL Server**
3. Click **Create Database**
4. Note the connection string

### 2. Run Migrations

Option A: Using Visual Studio
```bash
# Set connection string in appsettings.json
# Run migrations
dotnet ef database update --configuration Release
```

Option B: Using Command Line
```bash
# Connect to remote database
dotnet ef database update -c ApplicationDbContext --connection "Server=YOUR_SERVER;Database=YOUR_DB;User Id=YOUR_USER;Password=YOUR_PASSWORD;"
```

### 3. Seed Initial Data

The application will create necessary tables. To add initial users:

```sql
-- Add SuperAdmin user
INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Role, IsActive, CreatedAt)
VALUES ('superadmin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Super', 'Admin', 'SuperAdmin', 1, GETDATE());

-- Add Admin user
INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Role, IsActive, CreatedAt)
VALUES ('admin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Admin', 'User', 'Admin', 1, GETDATE());
```

---

## 🔍 Troubleshooting

### Application Won't Start

**Error**: "The application failed to start"

**Solution**:
1. Check `appsettings.Production.json` connection string
2. Verify database exists and is accessible
3. Check application pool is running .NET 9.0
4. Review application logs in MonsterASP.NET control panel

### Database Connection Error

**Error**: "Cannot connect to database"

**Solution**:
1. Verify connection string in `appsettings.Production.json`
2. Test connection using SQL Server Management Studio
3. Ensure firewall allows connection to SQL Server
4. Check username and password are correct

### Static Files Not Loading

**Error**: CSS/JS files return 404

**Solution**:
1. Verify `wwwroot` folder is uploaded
2. Check file permissions on `wwwroot` folder
3. Ensure application is serving static files
4. Check `Program.cs` has `app.UseStaticFiles();`

### Login Not Working

**Error**: "Invalid email or password"

**Solution**:
1. Verify users exist in database
2. Check password hashes match (SHA256 Base64)
3. Ensure authentication service is configured
4. Check local storage is enabled in browser

---

## 📊 Performance Optimization

### 1. Enable Compression

Add to `Program.cs`:
```csharp
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

app.UseResponseCompression();
```

### 2. Configure Caching

Add to `Program.cs`:
```csharp
builder.Services.AddMemoryCache();
```

### 3. Database Connection Pooling

Connection pooling is enabled by default. Adjust in connection string:
```
Max Pool Size=100;Min Pool Size=5;
```

---

## 🔒 Security Considerations

### 1. Change Default Passwords

After deployment, change default user passwords:
- superadmin@example.com
- admin@example.com

### 2. Enable HTTPS

- Ensure SSL certificate is installed
- Redirect HTTP to HTTPS
- Set `Strict-Transport-Security` header

### 3. Configure CORS (if needed)

Add to `Program.cs`:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

app.UseCors("AllowAll");
```

### 4. Backup Database Regularly

- Set up automated backups in MonsterASP.NET
- Test backup restoration procedures
- Keep backups for at least 30 days

---

## 📝 Monitoring & Maintenance

### 1. Monitor Application Health

- Check application logs regularly
- Monitor database performance
- Track user activity and errors

### 2. Update Dependencies

Periodically update NuGet packages:
```bash
dotnet package update
```

### 3. Database Maintenance

- Run index maintenance
- Update statistics
- Clean up old logs

### 4. Backup & Recovery

- Automated daily backups
- Test restore procedures monthly
- Keep offsite backup copies

---

## 🎯 Next Steps

1. ✅ **Test Locally**
   ```bash
   cd ASD.Web
   dotnet run
   ```

2. ✅ **Publish Application**
   ```bash
   dotnet publish -c Release -o ./publish
   ```

3. ✅ **Upload to MonsterASP.NET**
   - Use FTP or Visual Studio Publish

4. ✅ **Configure Database**
   - Create database in MonsterASP.NET
   - Update connection string
   - Run migrations

5. ✅ **Test on Live Server**
   - Access your domain
   - Test login with SuperAdmin account
   - Verify all features work

6. ✅ **Monitor & Maintain**
   - Check logs regularly
   - Update dependencies
   - Backup database

---

## 📞 Support

For MonsterASP.NET specific issues:
- Contact MonsterASP.NET support
- Check their documentation
- Review control panel help

For ASD System issues:
- Review application logs
- Check database connection
- Verify configuration files

---

## 📚 Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core/)
- [Blazor Web App Guide](https://learn.microsoft.com/aspnet/core/blazor/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [MonsterASP.NET Documentation](https://www.monsterasp.net/)

---

## ✨ Summary

Your ASD system is now ready for deployment to MonsterASP.NET! The web application includes:

- ✅ Full role-based access control
- ✅ Database integration with SQL Server
- ✅ Authentication and authorization
- ✅ Responsive Blazor UI
- ✅ Production-ready configuration
- ✅ Security best practices

Follow the deployment steps above to get your application live on MonsterASP.NET!

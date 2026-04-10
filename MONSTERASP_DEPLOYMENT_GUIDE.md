# ASD System - MonsterASP.NET Deployment Guide

## ⚠️ Important: Application Type Clarification

Your ASD system is built as a **MAUI (Multi-platform App UI) Desktop Application**, not a traditional ASP.NET web application. This is important for deployment decisions.

### Current Architecture
- **Framework**: .NET 9.0 MAUI
- **Type**: Desktop Application (Windows)
- **UI**: Blazor Components (embedded in MAUI)
- **Database**: SQL Server
- **Target Platform**: Windows 10.0.19041.0+

---

## Deployment Options

### Option 1: MonsterASP.NET (NOT Recommended)
MonsterASP.NET is designed for **ASP.NET web applications**, not MAUI desktop applications. It will **NOT work** for your current setup because:
- ❌ MAUI apps are desktop applications, not web applications
- ❌ MAUI apps run on client machines, not servers
- ❌ MonsterASP.NET cannot host Windows desktop executables
- ❌ Your app requires local database connections

### Option 2: Convert to ASP.NET Core Web Application (Recommended)
If you want to host on MonsterASP.NET, you need to **convert** your MAUI app to an ASP.NET Core Blazor Server/Web App:

**Advantages:**
- ✅ Can be hosted on MonsterASP.NET
- ✅ Accessible from any browser
- ✅ Multi-user support
- ✅ Centralized database management

**Disadvantages:**
- ⚠️ Requires significant refactoring
- ⚠️ Different architecture and deployment model
- ⚠️ Development time required

**Steps to Convert:**
1. Create new ASP.NET Core Blazor Server project
2. Copy Razor components from MAUI app
3. Update services and database context
4. Reconfigure authentication and authorization
5. Test thoroughly
6. Deploy to MonsterASP.NET

### Option 3: Deploy as Desktop Application (Recommended)
Keep your MAUI app as-is and distribute it as a desktop application:

**Distribution Methods:**
1. **Direct Distribution**
   - Package as `.exe` installer
   - Users download and install locally
   - Requires Windows 10+

2. **Windows Package Manager**
   - Publish to Windows Package Manager
   - Users install via `winget install asd`

3. **Microsoft Store**
   - Package as MSIX
   - Publish to Microsoft Store
   - Automatic updates

4. **GitHub Releases**
   - Package as ZIP or MSI
   - Host on GitHub Releases
   - Users download directly

### Option 4: Hybrid Approach
Deploy both versions:
- **Desktop App**: MAUI app for local/offline use
- **Web App**: ASP.NET Core web version for remote access

---

## If You Choose to Convert to ASP.NET Core Web App

### Step 1: Create New ASP.NET Core Blazor Server Project
```bash
dotnet new blazorserver -n ASD.Web
cd ASD.Web
```

### Step 2: Copy Database Context and Models
```bash
# Copy from ASD/Data and ASD/Models to ASD.Web
cp -r ../ASD/ASD/Data ./Data
cp -r ../ASD/ASD/Models ./Models
cp -r ../ASD/ASD/Services ./Services
```

### Step 3: Update appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_MONSTERASP_SERVER;Database=EMIS_DB;User Id=sa;Password=YOUR_PASSWORD;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

### Step 4: Configure Services in Program.cs
```csharp
// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie();

// Add Authorization
builder.Services.AddAuthorization();

// Add your services
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IRoleAuthorizationService, RoleAuthorizationService>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<DepartmentService>();
builder.Services.AddScoped<PayrollService>();
builder.Services.AddScoped<BudgetService>();
builder.Services.AddScoped<TransactionService>();
builder.Services.AddScoped<SyncService>();
```

### Step 5: Copy Razor Components
```bash
# Copy all .razor files from ASD/Pages to ASD.Web/Pages
cp -r ../ASD/ASD/Pages/* ./Pages/
```

### Step 6: Update Layout and Navigation
- Update `MainLayout.razor` for web layout
- Update `NavMenu.razor` for web navigation
- Remove MAUI-specific components

### Step 7: Configure Database Connection
```bash
# Update connection string in appsettings.json
# Run migrations
dotnet ef database update
```

### Step 8: Deploy to MonsterASP.NET

#### Via FTP:
1. Publish your app: `dotnet publish -c Release`
2. Connect to MonsterASP.NET via FTP
3. Upload files from `bin/Release/net9.0/publish/`
4. Configure application pool in MonsterASP.NET control panel

#### Via Visual Studio:
1. Right-click project → Publish
2. Select "Folder" profile
3. Configure MonsterASP.NET FTP settings
4. Publish directly

#### Via Command Line:
```bash
dotnet publish -c Release -o ./publish
# Then upload publish folder via FTP to MonsterASP.NET
```

### Step 9: Configure MonsterASP.NET
1. Log in to MonsterASP.NET control panel
2. Create new ASP.NET Core application
3. Set application pool to .NET 9.0
4. Configure connection string for SQL Server
5. Set up SSL certificate
6. Configure domain/subdomain

### Step 10: Database Setup on MonsterASP.NET
1. Create SQL Server database via control panel
2. Update connection string with MonsterASP.NET credentials
3. Run migrations: `dotnet ef database update`
4. Seed initial data (SuperAdmin user, etc.)

---

## Current MAUI App - Local Deployment

If you want to keep your MAUI app as-is:

### Package as Installer
```bash
# Create release build
dotnet publish -c Release -f net9.0-windows10.0.19041.0

# Package as MSIX (Windows Package)
# Use Windows Application Packaging Project
```

### Create Installer with WiX Toolset
```bash
# Install WiX Toolset
# Create .wxs file for installer
# Build MSI installer
```

### Distribute via GitHub
1. Create GitHub repository
2. Build release version
3. Create GitHub release
4. Upload executable/installer
5. Share download link

---

## Recommendation

**For MonsterASP.NET hosting**, you have two paths:

### Path A: Quick Deployment (Keep Current App)
- Keep MAUI app as-is
- Distribute as desktop application
- Users install locally
- No hosting needed

### Path B: Web Deployment (Recommended for MonsterASP.NET)
- Convert to ASP.NET Core Blazor Server
- Host on MonsterASP.NET
- Access from any browser
- Multi-user support
- Centralized database

---

## Questions to Help You Decide

1. **Do you need web access?** (multiple users from different locations)
   - Yes → Convert to web app and use MonsterASP.NET
   - No → Keep MAUI app and distribute locally

2. **Do you need 24/7 uptime?**
   - Yes → Web app on MonsterASP.NET
   - No → Desktop app is fine

3. **How many concurrent users?**
   - 1-10 users → Desktop app
   - 10+ users → Web app

4. **Do you need mobile access?**
   - Yes → Convert to web app
   - No → Desktop app is sufficient

---

## Support & Next Steps

If you decide to:
- **Keep MAUI app**: I can help you package and distribute it
- **Convert to web app**: I can help you refactor and deploy to MonsterASP.NET
- **Hybrid approach**: I can help you create both versions

Let me know which option you prefer, and I'll provide detailed implementation steps!

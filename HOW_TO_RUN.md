# How to Run the ASD System

## Problem
You're trying to run from the wrong directory!

## ❌ WRONG (This won't work):
```bash
cd c:\Users\user\source\repos\ASD
dotnet run
```
**Error:** "Couldn't find a project to run"

## ✅ CORRECT - Option 1 (Change directory first):
```bash
cd c:\Users\user\source\repos\ASD\ASD
dotnet run
```

## ✅ CORRECT - Option 2 (Use the batch file):
Double-click this file:
```
c:\Users\user\source\repos\ASD\RUN_SYSTEM.bat
```

## ✅ CORRECT - Option 3 (From terminal):
```bash
# From the ASD root folder
cd c:\Users\user\source\repos\ASD
dotnet run --project ASD\ASD.csproj
```

## File Paths Explained

```
c:\Users\user\source\repos\ASD\              ← Root folder (NO .csproj here)
c:\Users\user\source\repos\ASD\ASD\          ← Project folder (HAS .csproj here)
c:\Users\user\source\repos\ASD\ASD\ASD.csproj ← Project file
```

## Quick Start

### Method 1: Use the Batch File (Easiest)
1. Navigate to: `c:\Users\user\source\repos\ASD`
2. Double-click `RUN_SYSTEM.bat`
3. Done! System will start.

### Method 2: Terminal Command
```bash
cd c:\Users\user\source\repos\ASD\ASD
dotnet run
```

### Method 3: From PowerShell (Any Location)
```powershell
Set-Location "c:\Users\user\source\repos\ASD\ASD"
dotnet run
```

## After Running

The application will build and start. Look for:
```
Now listening on: http://localhost:7000
```

Then open your browser to: **http://localhost:7000**

## Login Credentials

**SuperAdmin:**
- Email: `admin@example.com`
- Password: `password123`

## What You Can Test

1. **User Management** - Admin → User Management
   - Shows only your 6 database users
   - Change passwords
   - Edit roles (Admin, SuperAdmin, Teaching Staff, Non Teaching Staff)

2. **Employee Records** - Employee → Records
3. **Departments** - Employee → Departments
4. **Finance** - Payroll, Budget, Transactions
5. **Attendance** - Daily Logs, Reports

## Troubleshooting

**If you see "Couldn't find a project":**
- You're in the wrong directory
- Make sure you're in: `c:\Users\user\source\repos\ASD\ASD`
- Or use the batch file: `RUN_SYSTEM.bat`

**If port is already in use:**
- Close any running instance
- Check Task Manager for "ASD.exe"
- Kill the process and try again

# Super Admin Role System Setup

## Overview
The ASD system now supports role-based access control with two roles:
- **Admin**: Can view attendance records and dashboards
- **SuperAdmin**: Full CRUD access to all system records

## What Was Changed

### 1. User Model (`Models/User.cs`)
Added `Role` property with default value "Admin":
```csharp
public string Role { get; set; } = "Admin";
```

### 2. Database Migration
Created migration `20251214_AddRoleToUsers.cs` to add Role column to Users table.

### 3. Authentication Service (`Services/AuthenticationService.cs`)
Added new method to retrieve current user with role:
```csharp
Task<User> GetCurrentUserWithRoleAsync()
```

### 4. Dashboard (`Pages/Dashboard.razor`)
Updated to show different views based on user role:
- **SuperAdmin**: Full management dashboard with CRUD tools
- **Admin**: Read-only dashboard with attendance records

## Setup Instructions

### Step 1: Apply Database Migration
```powershell
cd c:\Users\user\source\repos\ASD
dotnet ef database update
```

### Step 2: Create Super Admin User
Run the SQL script to create the super admin user:

**Option A: Using SQL Server Management Studio**
1. Open SQL Server Management Studio
2. Connect to: `LAPTOP-L8C0LUB2\SQLEXPRESS01`
3. Open database: `EMIS_DB`
4. Open file: `c:/Users/user/source/repos/ASD/CREATE_SUPER_ADMIN.sql`
5. Execute the script

**Option B: Using PowerShell**
```powershell
# Run the setup script
.\SETUP_SUPER_ADMIN.ps1
```

### Step 3: Rebuild and Run
```powershell
dotnet build
dotnet run
```

## Super Admin Credentials

**Email:** `superadmin@example.com`
**Password:** `password123`
**Role:** `SuperAdmin`

## Dashboard Views

### Super Admin Dashboard
When logged in as SuperAdmin, you'll see:
- **Total Users** - Count of all users in system
- **Total Employees** - Count of all employees
- **Total Departments** - Count of all departments
- **Attendance Records** - Count of all attendance records
- **Management Tools** - Quick access buttons:
  - Manage Employees
  - Manage Departments
  - Attendance Records
  - Payroll Management
  - Budget Management
  - Transactions
- **Charts** - Full analytics with all filters

### Admin Dashboard
When logged in as Admin, you'll see:
- **Today's Present** - Present employees today
- **Late Arrivals** - Late employees today
- **On Leave** - Employees on leave today
- **Absent** - Absent employees today
- **Attendance Trend** - 7/14/30 day trends
- **By Department** - Department-wise attendance
- **Status Distribution** - Status breakdown

## User Roles

### Admin Role
- View attendance records
- View dashboards
- View employee information
- View leave requests
- View payroll (read-only)
- View budgets (read-only)

### SuperAdmin Role
- **Full CRUD access** to all records:
  - Create, Read, Update, Delete Employees
  - Create, Read, Update, Delete Departments
  - Create, Read, Update, Delete Attendance Records
  - Create, Read, Update, Delete Payroll
  - Create, Read, Update, Delete Budgets
  - Create, Read, Update, Delete Transactions
  - Create, Read, Update, Delete Leave Requests
  - Create, Read, Update, Delete Users
- Access to all management tools
- Full system analytics

## Testing

### Test Super Admin Login
1. Navigate to login page
2. Enter email: `superadmin@example.com`
3. Enter password: `password123`
4. Click Login
5. You should see the Super Admin Dashboard with crown icon

### Test Admin Login
1. Navigate to login page
2. Enter email: `admin@example.com`
3. Enter password: `password123`
4. Click Login
5. You should see the regular Admin Dashboard

## Changing User Roles

To change a user's role from Admin to SuperAdmin:

```sql
UPDATE Users 
SET Role = 'SuperAdmin'
WHERE Email = 'user@example.com';
```

To change a SuperAdmin back to Admin:

```sql
UPDATE Users 
SET Role = 'Admin'
WHERE Email = 'user@example.com';
```

## Console Logging

When a user logs in, the console will show:
```
[DASHBOARD] Current user: superadmin@example.com, Role: SuperAdmin
```

This helps verify the role is being read correctly.

## Troubleshooting

### Super Admin Dashboard Not Showing
1. Check that migration was applied: `dotnet ef database update`
2. Verify user role in database: 
   ```sql
   SELECT Email, Role FROM Users WHERE Email = 'superadmin@example.com'
   ```
3. Clear browser cache and localStorage
4. Logout and login again

### Role Not Updating
1. Ensure migration was applied
2. Check that user record exists in database
3. Verify Role column was added to Users table:
   ```sql
   SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS 
   WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'Role'
   ```

## Next Steps

1. Apply the migration
2. Create the super admin user
3. Test login with both accounts
4. Verify dashboards show correctly
5. Test CRUD operations as SuperAdmin

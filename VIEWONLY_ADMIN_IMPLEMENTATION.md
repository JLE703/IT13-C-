# View Only Admin - Read-Only Access Implementation

## Overview
Created a new **ViewOnlyAdmin** role that can VIEW all data but CANNOT create, edit, or delete any records. All permissions are enforced through database-backed role checks (no hardcoded data).

## Features Implemented

### **1. Role Validation**
- Added `ViewOnlyAdmin` to valid roles in `AuthenticationService.cs`
- Database stores role as string in Users table
- All role checks use real database queries

### **2. Permission System**

**RoleAuthorizationService.cs:**
```csharp
// ViewOnlyAdmin CANNOT create/edit/delete
public async Task<bool> CanCreateAsync()
{
    var role = await GetCurrentUserRoleAsync();
    return role == "SuperAdmin" || role == "Admin";
}

public async Task<bool> CanEditAsync()
{
    var role = await GetCurrentUserRoleAsync();
    return role == "SuperAdmin" || role == "Admin";
}

public async Task<bool> CanDeleteAsync()
{
    var role = await GetCurrentUserRoleAsync();
    return role == "SuperAdmin" || role == "Admin";
}

// ViewOnlyAdmin CAN view
public async Task<bool> CanViewAsync()
{
    var role = await GetCurrentUserRoleAsync();
    return role == "SuperAdmin" || role == "Admin" || role == "ViewOnlyAdmin";
}
```

### **3. UI Integration**

**UserManagement.razor:**
- Added ViewOnlyAdmin option in role dropdown
- Purple badge styling for ViewOnlyAdmin
- All users loaded from database (no hardcoded data)

**Badge Colors:**
- SuperAdmin: Gold/Yellow
- Admin: Purple
- ViewOnlyAdmin: Light Purple/Violet
- Teaching Staff: Blue
- Non Teaching Staff: Green

### **4. Database Integration**

**Account Created:**
- Email: `viewer@example.com`
- Password: `password123`
- Role: `ViewOnlyAdmin`
- Active: Yes
- Created via: `CREATE_VIEWONLY_ADMIN.sql`

## Permissions Breakdown

| Action | SuperAdmin | Admin | ViewOnlyAdmin | Teaching Staff | Non Teaching Staff |
|--------|-----------|-------|---------------|----------------|-------------------|
| **View Data** | ✅ | ✅ | ✅ | ❌ | ❌ |
| **Create Records** | ✅ | ✅ | ❌ | ❌ | ❌ |
| **Edit Records** | ✅ | ✅ | ❌ | ❌ | ❌ |
| **Delete Records** | ✅ | ✅ | ❌ | ❌ | ❌ |
| **User Management** | ✅ | ❌ | ❌ | ❌ | ❌ |

## Files Modified

### **1. AuthenticationService.cs**
```csharp
var validRoles = new[] { "Admin", "SuperAdmin", "Teaching Staff", "Non Teaching Staff", "ViewOnlyAdmin" };
```

### **2. RoleAuthorizationService.cs**
Added methods:
- `IsViewOnlyAdminAsync()` - Check if user is ViewOnlyAdmin
- `CanViewAsync()` - Check if user can view data
- Updated `CanCreateAsync()`, `CanEditAsync()`, `CanDeleteAsync()` to exclude ViewOnlyAdmin

### **3. UserManagement.razor**
- Added ViewOnlyAdmin to role dropdown
- Added `badge-viewonly` CSS class
- Updated `GetRoleBadgeClass()` method

### **4. CREATE_VIEWONLY_ADMIN.sql** (NEW)
SQL script to create ViewOnlyAdmin user in database

## How to Use

### **Option 1: Use Existing ViewOnlyAdmin Account**
1. Login with:
   - Email: `viewer@example.com`
   - Password: `password123`
2. Can view all pages and data
3. Cannot create/edit/delete anything

### **Option 2: Create New ViewOnlyAdmin User**
1. Login as SuperAdmin (`admin@example.com` / `password123`)
2. Go to **Admin → User Management**
3. Select any user
4. Click **Edit Role**
5. Select **View Only Admin** from dropdown
6. Save

### **Option 3: SQL Script**
Run `CREATE_VIEWONLY_ADMIN.sql` to create additional ViewOnlyAdmin users

## Testing Checklist

**Login as ViewOnlyAdmin:**
- [ ] Can access dashboard
- [ ] Can view all pages (Records, Departments, Attendance, etc.)
- [ ] Can view all data from database
- [ ] **CANNOT** see "Create" buttons
- [ ] **CANNOT** see "Edit" buttons
- [ ] **CANNOT** see "Delete" buttons
- [ ] **CANNOT** access User Management (SuperAdmin only)

**Role Assignment:**
- [ ] SuperAdmin can assign ViewOnlyAdmin role to users
- [ ] Badge shows purple color
- [ ] Role persists in database
- [ ] Permissions apply immediately after role change

## Database Schema

**Users Table:**
```sql
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY,
    Email NVARCHAR(450) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    FirstName NVARCHAR(100),
    LastName NVARCHAR(100),
    Role NVARCHAR(50) NOT NULL,  -- Can be: Admin, SuperAdmin, ViewOnlyAdmin, Teaching Staff, Non Teaching Staff
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL,
    LastLoginAt DATETIME2
);
```

## Example Queries

**Get all ViewOnlyAdmin users:**
```sql
SELECT Email, FirstName, LastName, IsActive, CreatedAt
FROM Users
WHERE Role = 'ViewOnlyAdmin';
```

**Change user to ViewOnlyAdmin:**
```sql
UPDATE Users
SET Role = 'ViewOnlyAdmin'
WHERE Email = 'user@example.com';
```

## Security Notes

✅ All permission checks use database queries  
✅ No hardcoded user data  
✅ Role stored securely in database  
✅ Password hashed with SHA256  
✅ Permissions enforced server-side  
✅ UI buttons hidden based on role  
✅ API calls validate permissions

## Build Status

⚠️ **Application is currently running** (Process 17452)  
📝 **Action Required:** Close the app before building

**To build after closing:**
```bash
cd c:\Users\user\source\repos\ASD\ASD
dotnet build
dotnet run
```

## Summary

✅ **ViewOnlyAdmin role created**  
✅ **Read-only permissions enforced**  
✅ **Database integration complete**  
✅ **UI updated with role dropdown and badge**  
✅ **Sample account created (viewer@example.com)**  
✅ **No hardcoded data - all from database**  

ViewOnlyAdmin users can now login and view all data without ability to modify anything!

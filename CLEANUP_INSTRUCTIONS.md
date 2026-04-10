# Fix Users Table - Remove Test Users

## Problem
Your **User Management** page shows 18 users (including many "Test User" entries), but your **Records** page only shows 5-6 real employees. These should match.

## Solution
Run the cleanup SQL script to remove all test users from the database.

## Steps to Fix

### Option 1: Run SQL Script (Recommended)

1. **Open SQL Server Management Studio (SSMS)**

2. **Connect to your database:**
   - Server: `LAPTOP-L8C0LUB2\SQLEXPRESS01`
   - Database: `EMIS_DB`

3. **Open the cleanup script:**
   - File → Open → File
   - Navigate to: `c:\Users\user\source\repos\ASD\CLEANUP_TEST_USERS.sql`

4. **Run the script:**
   - Press **F5** or click **Execute**
   - The script will:
     - Show current users
     - Delete all test users
     - Show remaining users

5. **Verify the results:**
   - Check that only your 6 legitimate users remain
   - Refresh User Management page in the app

### Option 2: Manual SQL Commands

If you prefer to run commands manually, execute these in SSMS:

```sql
USE EMIS_DB;

-- Delete Test Users
DELETE FROM Users WHERE FirstName = 'Test User' OR LastName = 'Test User';

-- Delete test emails
DELETE FROM Users WHERE Email LIKE 'test_%@test.com';
DELETE FROM Users WHERE Email LIKE '%@example.com' AND Email NOT LIKE 'admin@example.com';

-- Verify remaining users
SELECT Email, FirstName, LastName, Role FROM Users ORDER BY Email;
```

## What Gets Deleted

❌ **Removed:**
- All users with "Test User" as name
- Users with email pattern: `test_*@test.com`
- Users with email pattern: `test_*@example.com`
- Users with GUID-like emails
- User named "testuser@example.com"

✅ **Kept:**
- admin@example.com (SuperAdmin)
- johnlee11@gmail.com
- kent@gmail.com
- Any other legitimate user emails you created

## Expected Result

After running the cleanup:

**User Management should show only:**
1. Admin User (admin@example.com)
2. Adrian lee (adrian@gmail.com)
3. Gavin Avery (avery@gmail.com)
4. Arnox Dexter (dexter@gmail.com)
5. Conrad Hayes (hayes@gmail.com)
6. Ivy Carl Benjamin (ivy@gmail.com)
7. Jonh Lee (john@gmail.com)
8. John Lee Echauri (johnlee411@gmail.com)
9. Kent Jovan (kent@gmail.com)
10. Patrick Alibao (patrick@gmail.com)

This should match your **Records** page.

## After Cleanup

1. **Close the running application**
2. **Restart the app:** `cd c:\Users\user\source\repos\ASD\ASD` then `dotnet run`
3. **Refresh User Management page**
4. **Verify only real users appear**

## Prevent Future Test Users

To avoid this happening again:

1. **Don't run test SQL scripts** like:
   - CREATE_TEST_USER.sql
   - FIX_TEST_USER.sql
   - PopulateTestData.sql

2. **Only create users through:**
   - Admin → Create User page in the app
   - Manual SQL with real user information

## Troubleshooting

**If you still see test users:**
- Refresh the page (Ctrl+F5)
- Restart the application
- Check the SQL script ran successfully (no errors)

**If you accidentally deleted real users:**
- Re-create them using: Admin → Create User in the app
- Make sure to create corresponding employee records

## File Locations

- Cleanup Script: `c:\Users\user\source\repos\ASD\CLEANUP_TEST_USERS.sql`
- This Guide: `c:\Users\user\source\repos\ASD\CLEANUP_INSTRUCTIONS.md`

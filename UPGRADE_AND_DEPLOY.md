# MonsterASP.NET - Upgrade and Deploy Guide

## Your Account Details

**Control Panel**: https://admin.monsterasp.net
**Email**: johnleechauri@gmail.com
**Activation Code**: 66295

---

## Step 1: Activate Your Account

1. Click the **"Activate your account"** button in the email
2. Or go to: https://admin.monsterasp.net
3. Log in with your email and password
4. Complete any verification steps

---

## Step 2: Upgrade to Premium Plan

1. Log in to your MonsterASP.NET control panel
2. Go to **Billing** or **Upgrade Plan**
3. Select a **Premium plan** (e.g., Professional or Business)
   - Includes ASP.NET Core hosting
   - Includes SQL Server database
   - Includes custom domain support
4. Complete payment
5. Wait for upgrade to complete (usually instant)

---

## Step 3: Create Website

Once upgraded:

1. Click **Websites** → **+ Create**
2. Fill in:
   - Website Name: `ASD System`
   - Domain: Your domain or subdomain
   - Application Type: **ASP.NET Core**
   - .NET Framework: **.NET 9.0**
3. Click **Create**
4. Wait 2-5 minutes

---

## Step 4: Create Database

1. Click **Databases** → **+ Create**
2. Fill in:
   - Database Name: `EMIS_DB`
   - Type: **SQL Server**
   - Username: `sa`
   - Password: Create strong password
3. Click **Create**
4. Wait 1-2 minutes

---

## Step 5: Collect Credentials

After website and database are created, gather:

**FTP Credentials** (from website details):
- FTP Host
- FTP Username
- FTP Password

**Database Credentials** (from database details):
- SQL Server Address
- Database Name: EMIS_DB
- Database Username: sa
- Database Password

---

## Step 6: Deploy Application

Open PowerShell and run:

```powershell
cd c:\Users\user\source\repos\ASD

.\DEPLOY_TO_MONSTERASP.ps1 `
  -FtpHost "your_ftp_host" `
  -FtpUsername "your_ftp_username" `
  -FtpPassword "your_ftp_password" `
  -SqlServer "your_sql_server" `
  -SqlDatabase "EMIS_DB" `
  -SqlUsername "sa" `
  -SqlPassword "your_db_password"
```

---

## Step 7: Test

1. Access your domain: https://yourdomain.com
2. Login: superadmin@example.com / password123
3. Verify dashboard loads

---

## Test Accounts

- **SuperAdmin**: superadmin@example.com / password123
- **Admin**: admin@example.com / password123

**Change passwords immediately after first login!**

---

## Next Steps

1. Activate account
2. Upgrade to Premium plan
3. Create website and database
4. Run deployment script
5. Test application

Your application is ready to deploy!

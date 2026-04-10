# MonsterASP.NET Setup Guide for ASD System

## Overview

This guide walks you through setting up your ASD System web application on MonsterASP.NET.

---

## Step 1: Create a Website

In MonsterASP.NET Control Panel:

1. Click **Websites** in the left menu
2. Click **+ Create** button
3. Fill in the form:
   - Website Name: `ASD System`
   - Domain: Enter your domain
   - Application Type: ASP.NET Core
   - .NET Framework: .NET 9.0
   - Application Pool: Create new
   - Physical Path: `/` (root)

4. Click **Create** button

Wait 2-5 minutes for the website to be created.

---

## Step 2: Create a SQL Server Database

In MonsterASP.NET Control Panel:

1. Click **Databases** in the left menu
2. Click **+ Create** button
3. Fill in the form:
   - Database Name: `EMIS_DB`
   - Database Type: SQL Server
   - Username: `sa`
   - Password: Create a strong password

4. Click **Create** button

Wait 1-2 minutes for the database to be created.

---

## Step 3: Gather Your Credentials

After completing Steps 1 and 2, collect:

**FTP Credentials:**
- FTP Host: ftp.yourdomain.com
- FTP Username: (from website details)
- FTP Password: (from website details)

**Database Credentials:**
- SQL Server Address: (from database details)
- Database Name: EMIS_DB
- Database Username: sa
- Database Password: (the password you created)

---

## Step 4: Deploy the Application

Once you have all credentials, run the deployment script in PowerShell:

```powershell
cd c:\Users\user\source\repos\ASD

.\DEPLOY_TO_MONSTERASP.ps1 `
  -FtpHost "ftp.yourdomain.com" `
  -FtpUsername "your_ftp_username" `
  -FtpPassword "your_ftp_password" `
  -SqlServer "sql.monsterasp.net" `
  -SqlDatabase "EMIS_DB" `
  -SqlUsername "sa" `
  -SqlPassword "your_db_password"
```

The script will upload files, create tables, and configure the application.

---

## Step 5: Test Your Application

1. Open your browser
2. Navigate to: https://yourdomain.com
3. Login with: superadmin@example.com / password123

---

## Test Accounts

SuperAdmin: superadmin@example.com / password123
Admin: admin@example.com / password123

Change these passwords immediately after first login!

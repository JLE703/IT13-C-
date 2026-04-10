# MonsterASP.NET Deployment - Quick Start (5 Minutes)

## Your Account Details
```
Website: emis.runasp.net
FTP: eis46913.runasp.net / eis46913
Database: db35293.databaseasp.net / db35293
```

## 3 Simple Steps

### 1️⃣ Upload Files (2 min)
**Via Windows File Explorer:**
1. Open File Explorer → Address bar → `ftp://eis46913.runasp.net`
2. Login with username `eis46913`
3. Go to `www.root` folder
4. Open another window: `c:\Users\user\source\repos\ASD\ASD.Web\publish\`
5. Drag all files to FTP window

**Or use FileZilla/MonsterASP.NET file manager**

### 2️⃣ Create Database (1 min)
1. MonsterASP.NET Control Panel → Databases → db35293 → Query Tool
2. Run this SQL:
```sql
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
    INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Role, IsActive, CreatedAt)
    VALUES 
    ('superadmin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Super', 'Admin', 'SuperAdmin', 1, GETDATE()),
    ('admin@example.com', 'n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=', 'Admin', 'User', 'Admin', 1, GETDATE());
END
```

### 3️⃣ Configure & Test (2 min)
1. MonsterASP.NET → Websites → emis.runasp.net → Overview
2. Set Environment Variable: `ASPNETCORE_ENVIRONMENT` = `Production`
3. Click Restart
4. Open browser: `https://emis.runasp.net`
5. Login: `superadmin@example.com` / `password123`

## ✅ Done!
Your app is live!

## 🔧 If Something Goes Wrong
- Check files uploaded: MonsterASP.NET → Files → www.root
- Check logs: MonsterASP.NET → Websites → emis.runasp.net → Logs
- Verify database: MonsterASP.NET → Databases → db35293 → Query Tool → `SELECT * FROM Users`
- Restart app: MonsterASP.NET → Websites → emis.runasp.net → Restart

## 📝 Full Guide
See: `DEPLOY_TO_MONSTERASP.md` for detailed instructions

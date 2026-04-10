# Troubleshooting ASD System Deployment

## Issue: "This site can't be reached" Error

### Common Causes & Solutions

#### 1. Application Pool Not Started
**Solution:**
1. Go to MonsterASP.NET control panel
2. Click **Websites** → **emis.runasp.net**
3. Click **Overview**
4. Check if application pool is running
5. If not, restart the application pool

#### 2. Application Initialization Time
**Solution:**
- Wait 2-5 minutes after uploading files
- The application pool needs time to start and load all assemblies
- Refresh the browser after waiting

#### 3. Configuration Issues
**Solution:**
1. Verify `appsettings.Production.json` has correct connection string
2. Check database connection details are correct
3. Ensure database is accessible from the web server

#### 4. Missing Dependencies
**Solution:**
1. Verify all files were uploaded from publish folder
2. Check that .NET 9.0 runtime is installed on server
3. Ensure all DLL files are present

### Quick Fix Steps

1. **Wait & Refresh**
   - Wait 3-5 minutes
   - Refresh browser (Ctrl+F5 for hard refresh)

2. **Restart Application Pool**
   - Go to MonsterASP.NET control panel
   - Websites → emis.runasp.net → Restart

3. **Check Application Logs**
   - Go to MonsterASP.NET control panel
   - Look for error logs or event viewer
   - Check for any error messages

4. **Verify Database Connection**
   - Test connection to db35293.databaseasp.net
   - Verify credentials are correct
   - Ensure firewall allows connection

### If Still Not Working

1. Contact MonsterASP.NET support
2. Provide them with:
   - Website name: emis.runasp.net
   - Error message from logs
   - Deployment date and time
   - Steps you've already tried

### Expected Behavior

Once working, you should see:
- ASD System login page
- Email and password fields
- Login button
- Register link

### Test Login

After application loads:
- **Email**: superadmin@example.com
- **Password**: password123

---

## Deployment Checklist

- [ ] Website created on MonsterASP.NET
- [ ] Database created on MonsterASP.NET
- [ ] All files uploaded from publish folder
- [ ] Database tables created via SQL script
- [ ] Application pool restarted
- [ ] Waited 3-5 minutes for initialization
- [ ] Refreshed browser (Ctrl+F5)
- [ ] Application loads successfully
- [ ] Can login with test credentials
- [ ] Changed default passwords

---

## Next Steps

1. **Wait for Application to Start** (3-5 minutes)
2. **Refresh Browser** (Ctrl+F5)
3. **Try Again** - Should see login page
4. **Login** with superadmin@example.com / password123
5. **Change Passwords** for security

If application still doesn't load after 10 minutes, check MonsterASP.NET logs or contact support.

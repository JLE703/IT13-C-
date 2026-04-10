# ASD System - Complete User Flow Guide

## 📋 Table of Contents
1. [System Overview](#system-overview)
2. [Getting Started](#getting-started)
3. [Admin User Flow](#admin-user-flow)
4. [Employee User Flow](#employee-user-flow)
5. [Common Tasks](#common-tasks)
6. [Troubleshooting](#troubleshooting)

---

## System Overview

**ASD (EMIS)** - Employee Management Information System is a comprehensive platform for managing:
- Employee records and information
- Attendance tracking and verification
- Leave requests and management
- Payroll and financial operations
- Department management
- Budget and transaction tracking

### System Roles
- **Admin**: Full system access, manages employees, attendance, finance, and reports
- **Employee**: Limited access, views own data, submits leave requests, tracks attendance

### Login Credentials

**Admin Account:**
```
Email: admin@example.com
Password: password123
Role: Administrator
```

**Sample Employee Accounts:**
```
Email: johnlee11@gmail.com
Password: password123
Role: Employee

Email: kent@gmail.com
Password: password123
Role: Employee

Email: testuser@example.com
Password: password123
Role: Employee
```

---

## Getting Started

### Step 1: Access the System
1. Open your web browser
2. Navigate to: `http://localhost:7000`
3. You'll see the Login page

### Step 2: Login
1. Enter your email address
2. Enter your password
3. Click **"Login"** button
4. System will redirect to your dashboard

### Step 3: Understand Your Role
- **Admin users** see the Admin Dashboard with system-wide statistics
- **Employee users** see the Employee Dashboard with personal information

---

## Admin User Flow

### Dashboard Overview

**Route:** `/` (Home)

The Admin Dashboard displays:
- **Attendance Statistics**: Today's attendance summary
- **Charts**: 
  - Attendance trend (7-day history)
  - Department distribution
  - Status breakdown
- **Recent Attendance Records**: Latest 5 attendance entries
- **Upcoming Leave Requests**: Pending leave requests

---

### 1. Attendance Management

#### View Daily Attendance Logs

**Route:** `/attendance/daily`

**Steps:**
1. Click **"Attendance"** in sidebar
2. Click **"Daily Logs"**
3. You'll see all attendance records

**Features:**
- **Filter by Date**: Select a date to view records for that day
- **Filter by Status**: Select Present, Absent, Late, or On Leave
- **Filter by Employee ID**: Search for specific employee
- **Verify Attendance**: 
  - Click **"Verify In"** to confirm time in
  - Click **"Verify Out"** to confirm time out
  - Verified records show timestamp
- **Edit Record**: Click **"Edit"** to modify details
- **Delete Record**: Click **"Delete"** to remove record
- **Generate Report**: Click **"Generate"** to load all records

#### Pending Leave Requests

**Route:** `/attendance/pending-leave-requests`

**Steps:**
1. Click **"Attendance"** in sidebar
2. Click **"Pending Leave Requests"**
3. View all pending leave requests from employees

**Actions:**
- **Approve**: Click **"Approve"** to accept leave request
- **Reject**: Click **"Reject"** to deny leave request
- **View Details**: Click employee name to see full request

---

### 2. Employee Management

#### View Employee Records

**Route:** `/employee/records`

**Steps:**
1. Click **"Employee"** in sidebar
2. Click **"Records"**
3. View all employee records in table format

**Features:**
- **Search**: Use search bar to find employees by name/ID
- **Pagination**: Navigate through pages (10 records per page)
- **View Details**: Click employee name to see full profile
- **Edit Employee**: Click **"Edit"** button to modify information
- **Delete Employee**: Click **"Delete"** to remove employee

#### Add New Employee

**Route:** `/employee/records` → Click **"Add Employee"**

**Steps:**
1. Click **"Employee"** → **"Records"**
2. Click **"Add Employee"** button
3. Fill in employee details:
   - First Name
   - Last Name
   - Email
   - Employee ID
   - Position
   - Department (select from dropdown)
   - Employment Type (Full-Time, Part-Time, Contract)
   - Work Schedule (9-5, 8-4, etc.)
   - Joining Date
4. Click **"Save"**
5. Employee appears in records list

#### Manage Departments

**Route:** `/employee/departments`

**Steps:**
1. Click **"Employee"** in sidebar
2. Click **"Departments"**
3. View all departments with employee counts

**Actions:**
- **Add Department**: Click **"Add Department"** button
  - Enter department name
  - System auto-assigns icon based on name
  - Click **"Save"**
- **Edit Department**: Click **"Edit"** to modify
- **Delete Department**: Click **"Delete"** to remove
- **View Employees**: See count of employees per department

---

### 3. Finance Management

#### Payroll Management

**Route:** `/finance/payroll`

**Steps:**
1. Click **"Finance"** in sidebar
2. Click **"Payroll"**
3. View all payroll records

**Create New Payroll:**
1. Click **"New Payroll"** button
2. Select employee
3. Enter payroll period (YYYY-MM format)
4. Enter salary components:
   - Basic Salary
   - Allowances
   - Deductions
   - Tax
5. Net Salary auto-calculates
6. Select status (Pending, Approved, Paid)
7. Add remarks (optional)
8. Click **"Save"**

**Manage Payroll:**
- **View Details**: Click **"View"** to see full payroll details
- **Edit**: Click **"Edit"** to modify payroll
- **Delete**: Click **"Delete"** to remove payroll

#### Deductions Management

**Route:** `/finance/deductions`

**Steps:**
1. Click **"Finance"** in sidebar
2. Click **"Deductions"**
3. View all deductions across payroll

**Features:**
- **Statistics**: Total deductions, total tax, average net salary
- **Filter by Status**: View by Pending, Approved, or Paid
- **View Details**: See deduction breakdown per employee

#### Budget Management

**Route:** `/finance/budget`

**Steps:**
1. Click **"Finance"** in sidebar
2. Click **"Budget"**
3. View all department budgets

**Create New Budget:**
1. Click **"Add Budget"** button
2. Enter budget details:
   - Department Name
   - Allocated Amount
   - Fiscal Year
3. Click **"Save"**

**Manage Budget:**
- **View Usage**: Color-coded bar shows budget usage
  - Green: 0-75% used
  - Yellow: 75-90% used
  - Red: 90%+ used
- **Edit**: Click **"Edit"** to modify budget
- **Delete**: Click **"Delete"** to remove budget

#### Transaction Management

**Route:** `/finance/transactions`

**Steps:**
1. Click **"Finance"** in sidebar
2. Click **"Transactions"**
3. View all financial transactions

**Create New Transaction:**
1. Click **"New Transaction"** button
2. Enter transaction details:
   - Transaction Date
   - Type (Income, Expense, Transfer)
   - Category
   - Amount
   - From Account
   - To Account
   - Reference Number
   - Description
3. Click **"Save"**

**Manage Transactions:**
- **Search**: Find transactions by description/category/reference
- **Filter by Type**: View Income, Expense, or Transfer transactions
- **Delete**: Click **"Delete"** to remove transaction

---

## Employee User Flow

### Employee Dashboard

**Route:** `/employee-dashboard`

The Employee Dashboard displays:
- **Personal Statistics**:
  - Total Attendance Days
  - Present Days
  - Absent Days
  - Late Days
- **Charts**:
  - Attendance Trend (7-day history)
  - Monthly Breakdown
- **Recent Attendance Records**: Last 5 attendance entries
- **Quick Actions**: Links to other employee features

---

### 1. Attendance Tracking

#### View Attendance Records

**Route:** `/employee/attendance`

**Steps:**
1. Click **"Attendance Records"** in sidebar
2. View your attendance history

**Features:**
- **Statistics**: Shows present, absent, late, and on-leave counts
- **Filtering**: Filter by status and date range
- **Verification Status**: See which records are verified by admin
- **Pagination**: Navigate through records (10 per page)

#### Time Clock (Check In/Out)

**Route:** `/employee/timeclock`

**Steps:**
1. Click **"Time Clock"** in sidebar
2. Click **"Check In Now"** to record arrival
3. Your attendance record is created
4. Click **"Time In"** to confirm arrival time
5. Click **"Time Out"** when leaving
6. Record is saved to database

**Features:**
- **Current Time**: Shows real-time clock
- **Status**: Displays current check-in status
- **History**: View today's time entries

---

### 2. Leave Management

#### View Leave Requests

**Route:** `/employee/leave`

**Steps:**
1. Click **"Leave Requests"** in sidebar
2. View your leave requests and balance

**Tabs:**
- **All**: All leave requests (approved, rejected, pending)
- **Pending**: Awaiting admin approval
- **Approved**: Approved leave requests

**Leave Balance:**
- Shows available leave days
- Shows used leave days
- Shows pending requests

#### Submit Leave Request

**Steps:**
1. Click **"Leave Requests"** in sidebar
2. Click **"Request Leave"** button
3. Fill in leave details:
   - Leave Type (Sick, Vacation, Personal, etc.)
   - Start Date
   - End Date
   - Reason
4. Click **"Submit"**
5. Request appears in "Pending" tab
6. Admin reviews and approves/rejects

---

### 3. Payroll & Deductions

#### View My Deductions

**Route:** `/employee/deductions`

**Steps:**
1. Click **"My Deductions"** in sidebar
2. View your payroll deductions

**Features:**
- **Statistics**:
  - Total Deductions (sum of all deductions)
  - Total Tax (sum of all taxes)
  - Average Net Salary (per payroll period)
- **Filter by Status**: View Pending, Approved, or Paid payroll
- **Payroll Details**:
  - Period
  - Basic Salary
  - Allowances
  - Deductions
  - Tax
  - Net Salary
  - Status

---

### 4. Profile Management

#### View My Profile

**Route:** `/employee/profile`

**Steps:**
1. Click **"My Profile"** in sidebar
2. View your complete employee information

**Sections:**
- **Personal Information**: Name, email, phone
- **Employment Details**: Position, department, employment type
- **Address Information**: Current address
- **Emergency Contact**: Emergency contact person and phone

**Note:** Profile is read-only. Contact admin to update information.

---

## Common Tasks

### Task 1: Create a New Employee

**Who:** Admin

**Steps:**
1. Login as admin
2. Navigate to **Employee** → **Records**
3. Click **"Add Employee"** button
4. Fill in all required fields
5. Select department from dropdown
6. Click **"Save"**
7. New employee appears in records list
8. Employee can now login with their email

---

### Task 2: Record Attendance

**Who:** Employee (Self-Service) or Admin (Manual Entry)

**Employee Self-Service:**
1. Login as employee
2. Go to **Time Clock**
3. Click **"Check In Now"** when arriving
4. Click **"Time Out"** when leaving
5. Attendance is recorded automatically

**Admin Manual Entry:**
1. Login as admin
2. Go to **Attendance** → **Daily Logs**
3. Click **"Add Record"** (if available)
4. Enter attendance details
5. Click **"Save"**

---

### Task 3: Verify Attendance

**Who:** Admin

**Steps:**
1. Login as admin
2. Go to **Attendance** → **Daily Logs**
3. Find the attendance record
4. Click **"Verify In"** to confirm time in
5. Click **"Verify Out"** to confirm time out
6. Record shows "Verified" badge with timestamp

---

### Task 4: Process Leave Request

**Who:** Admin

**Steps:**
1. Login as admin
2. Go to **Attendance** → **Pending Leave Requests**
3. Review employee's leave request
4. Click **"Approve"** to accept or **"Reject"** to deny
5. Employee receives notification
6. Status updates in their leave requests

---

### Task 5: Create Payroll

**Who:** Admin

**Steps:**
1. Login as admin
2. Go to **Finance** → **Payroll**
3. Click **"New Payroll"** button
4. Select employee
5. Enter payroll period (YYYY-MM)
6. Enter salary components:
   - Basic Salary
   - Allowances
   - Deductions
   - Tax
7. Net Salary auto-calculates
8. Click **"Save"**
9. Payroll appears in list
10. Employee can view in **My Deductions**

---

### Task 6: Manage Budget

**Who:** Admin

**Steps:**
1. Login as admin
2. Go to **Finance** → **Budget**
3. Click **"Add Budget"** button
4. Enter department name
5. Enter allocated amount
6. Enter fiscal year
7. Click **"Save"**
8. Budget appears in list with usage indicator

---

### Task 7: View Reports

**Who:** Admin

**Steps:**
1. Login as admin
2. Go to **Attendance** → **Daily Logs**
3. Use filters to select data
4. Click **"Generate"** to load records
5. View results in table
6. Click **"Export to CSV"** to download
7. Click **"Print"** to print report

---

## Troubleshooting

### Issue: Cannot Login

**Possible Causes:**
- Incorrect email or password
- User account doesn't exist
- Account is inactive

**Solution:**
1. Verify email address is correct
2. Check password (case-sensitive)
3. Contact admin to create account if needed
4. Ask admin to activate account if inactive

---

### Issue: Employee Not Appearing in Dropdown

**Possible Causes:**
- Employee record not created yet
- Employee is inactive

**Solution:**
1. Create employee record first via **Employee** → **Records** → **Add Employee**
2. Ensure employee is marked as active
3. Refresh the page

---

### Issue: Attendance Record Not Saving

**Possible Causes:**
- Employee doesn't have a record in system
- Database connection issue
- Missing required fields

**Solution:**
1. Ensure employee exists in system
2. Fill in all required fields
3. Check browser console for errors
4. Refresh page and try again

---

### Issue: Leave Request Not Submitting

**Possible Causes:**
- Employee doesn't have employee record
- Date range is invalid
- Missing required fields

**Solution:**
1. Contact admin to create employee record
2. Ensure start date is before end date
3. Fill in all required fields
4. Check browser console for errors

---

### Issue: Payroll Not Appearing for Employee

**Possible Causes:**
- Payroll not created yet
- Employee ID mismatch
- Payroll is for different period

**Solution:**
1. Admin should create payroll via **Finance** → **Payroll** → **New Payroll**
2. Ensure correct employee is selected
3. Verify payroll period matches
4. Employee can view in **My Deductions** after creation

---

### Issue: Department Dropdown Empty

**Possible Causes:**
- No departments created yet
- Database connection issue

**Solution:**
1. Admin should create departments via **Employee** → **Departments** → **Add Department**
2. Refresh page after creating departments
3. Check browser console for errors

---

## Quick Reference

### Admin Navigation
```
Dashboard (/)
├── Attendance
│   ├── Daily Logs (/attendance/daily)
│   └── Pending Leave Requests (/attendance/pending-leave-requests)
├── Employee
│   ├── Records (/employee/records)
│   └── Departments (/employee/departments)
├── Finance
│   ├── Payroll (/finance/payroll)
│   ├── Deductions (/finance/deductions)
│   ├── Budget (/finance/budget)
│   └── Transactions (/finance/transactions)
└── Settings (/settings)
```

### Employee Navigation
```
My Dashboard (/employee-dashboard)
├── Attendance Records (/employee/attendance)
├── Time Clock (/employee/timeclock)
├── Leave Requests (/employee/leave)
├── My Deductions (/employee/deductions)
└── My Profile (/employee/profile)
```

---

## Key Features Summary

### ✅ Attendance Management
- Daily attendance tracking
- Time clock check-in/out
- Attendance verification
- Attendance reports

### ✅ Employee Management
- Employee records CRUD
- Department management
- Employee profiles
- Employee search

### ✅ Leave Management
- Leave request submission
- Leave approval workflow
- Leave balance tracking
- Leave history

### ✅ Finance Management
- Payroll creation and tracking
- Deduction management
- Budget allocation and tracking
- Transaction management

### ✅ Reporting
- Attendance reports
- Payroll reports
- Budget reports
- Export to CSV
- Print functionality

---

## Support

For issues or questions:
1. Check the Troubleshooting section
2. Review this guide for step-by-step instructions
3. Contact system administrator
4. Check browser console for error messages

---

**Last Updated:** December 2024
**System Version:** 1.0
**Database:** EMIS_DB (SQL Server)

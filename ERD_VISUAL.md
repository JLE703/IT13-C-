# ASD System - Visual ERD with Connections

## Complete Visual ERD Diagram

```
╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
║                                    ASD EMPLOYEE MANAGEMENT SYSTEM - ERD                                       ║
╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝


                                          ┌─────────────────────┐
                                          │      USERS          │
                                          ├─────────────────────┤
                                          │ Id (PK)             │
                                          │ Email (UK)          │
                                          │ PasswordHash        │
                                          │ FirstName           │
                                          │ LastName            │
                                          │ IsActive            │
                                          │ CreatedAt           │
                                          │ LastLoginAt         │
                                          └─────────────────────┘
                                                    │
                                                    │ authenticates
                                                    │
                                                    ▼
                    ┌───────────────────────────────────────────────────────────────┐
                    │                      EMPLOYEES                                │
                    ├───────────────────────────────────────────────────────────────┤
                    │ Id (PK)                                                       │
                    │ EmployeeId (UK) ◄──────────────────────────────────────────┐  │
                    │ FirstName                                                  │  │
                    │ LastName                                                   │  │
                    │ Email                                                      │  │
                    │ Phone                                                      │  │
                    │ Position                                                   │  │
                    │ Department ──────────────────────────────────┐            │  │
                    │ EmploymentType                               │            │  │
                    │ WorkSchedule                                 │            │  │
                    │ JoiningDate                                  │            │  │
                    │ IsActive                                     │            │  │
                    │ PhotoUrl                                     │            │  │
                    │ DateOfBirth                                  │            │  │
                    │ Gender                                       │            │  │
                    │ MaritalStatus                                │            │  │
                    │ BloodGroup                                   │            │  │
                    │ Address                                      │            │  │
                    │ City                                         │            │  │
                    │ State                                        │            │  │
                    │ Country                                      │            │  │
                    │ PostalCode                                   │            │  │
                    │ EmergencyContactName                         │            │  │
                    │ EmergencyContactNumber                       │            │  │
                    │ ManagerName                                  │            │  │
                    │ JobDescription                               │            │  │
                    └───────────────────────────────────────────────────────────────┘
                            │                    │                    │
                            │ (1:N)              │ (string ref)       │ (1:N)
                            │                    │                    │
                ┌───────────┴────────────┬───────┴──────────┐        │
                │                        │                  │        │
                ▼                        ▼                  ▼        │
        ┌──────────────────┐    ┌──────────────────┐    ┌──────────────────┐
        │ ATTENDANCE       │    │  DEPARTMENTS     │    │ LEAVE REQUESTS   │
        ├──────────────────┤    ├──────────────────┤    ├──────────────────┤
        │ AttendanceId(PK) │    │ Id (PK)          │    │LeaveRequestId(PK)│
        │ EmployeeId (FK)  │    │ Name             │    │ EmployeeId (FK)  │
        │ AttendanceDate   │    │ Description      │    │ LeaveType        │
        │ TimeIn           │    │ Icon             │    │ StartDate        │
        │ TimeOut          │    │ IsActive         │    │ EndDate          │
        │ Status           │    │ CreatedDate      │    │ Days (computed)  │
        │ IsLate           │    │ UpdatedDate      │    │ Reason           │
        │ LateMinutes      │    └──────────────────┘    │ Status           │
        │ CreatedDate      │            │               │ ApprovedBy       │
        └──────────────────┘            │ (1:N)         │ ApprovalDate     │
                                        │               │ CreatedDate      │
                                        ▼               └──────────────────┘
                                ┌──────────────────┐            │
                                │    BUDGETS       │            │ (1:N)
                                ├──────────────────┤            │
                                │ Id (PK)          │            ▼
                                │ DepartmentName   │    ┌──────────────────┐
                                │ AllocatedAmount  │    │ LEAVE BALANCES   │
                                │ SpentAmount      │    ├──────────────────┤
                                │ FiscalYear       │    │LeaveBalanceId(PK)│
                                │ Status           │    │ EmployeeId (FK)  │
                                │ Notes            │    │ LeaveType        │
                                │ CreatedDate      │    │ TotalDays        │
                                │ UpdatedDate      │    │ UsedDays         │
                                └──────────────────┘    │ RemainingDays    │
                                        │               │ Year             │
                                        │ (1:N)         └──────────────────┘
                                        │
                                        ▼
                                ┌──────────────────┐
                                │  TRANSACTIONS    │
                                ├──────────────────┤
                                │ Id (PK)          │
                                │ TransactionDate  │
                                │ TransactionType  │
                                │ Category         │
                                │ Amount           │
                                │ FromAccount      │
                                │ ToAccount        │
                                │ ReferenceNumber  │
                                │ Status           │
                                │ Description      │
                                │ CreatedDate      │
                                │ UpdatedDate      │
                                └──────────────────┘


        ┌──────────────────┐    ┌──────────────────┐    ┌──────────────────┐
        │    PAYROLLS      │    │   DEDUCTIONS     │    │   DOCUMENTS      │
        ├──────────────────┤    ├──────────────────┤    ├──────────────────┤
        │ Id (PK)          │    │ Id (PK)          │    │ Id (PK)          │
        │ EmployeeId (FK)  │◄───│ EmployeeId (FK)  │    │ FileName         │
        │ EmployeeName     │    │ EmployeeName     │    │ FileType         │
        │ PayrollPeriod    │    │ DeductionType    │    │ DocumentType     │
        │ BasicSalary      │    │ Amount           │    │ Description      │
        │ Allowances       │    │ DeductionPeriod  │    │ UploadDate       │
        │ Deductions       │    │ Description      │    │ UploadedBy       │
        │ Tax              │    │ Status           │    └──────────────────┘
        │ NetSalary        │    │ CreatedDate      │
        │ Status           │    │ UpdatedDate      │
        │ Remarks          │    └──────────────────┘
        │ CreatedDate      │
        │ UpdatedDate      │
        └──────────────────┘


        ┌──────────────────┐    ┌──────────────────┐    ┌──────────────────┐
        │  ACTIVITY LOGS   │    │      NOTES       │    │      SKILLS      │
        ├──────────────────┤    ├──────────────────┤    ├──────────────────┤
        │ Id (PK)          │    │ Id (PK)          │    │ Id (PK)          │
        │ Title            │    │ Title            │    │ Name             │
        │ Description      │    │ Content          │    │ Category         │
        │ Details          │    │ IsImportant      │    │ ProficiencyLevel │
        │ ActionType       │    │ CreatedBy        │    │ YearsOfExperience│
        │ Timestamp        │    │ CreatedAt        │    └──────────────────┘
        │ PerformedBy      │    │ UpdatedBy        │
        └──────────────────┘    │ UpdatedAt        │
                                └──────────────────┘
```

---

## Connection Legend

```
┌─────────────────────────────────────────────────────────────┐
│                    CONNECTION SYMBOLS                       │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│  ◄───  Foreign Key Reference (FK)                          │
│  ──►   Data Flow Direction                                 │
│  │     Connection Line                                     │
│  ▼     Points to Related Table                             │
│                                                             │
│  (PK)  Primary Key                                         │
│  (FK)  Foreign Key                                         │
│  (UK)  Unique Key                                          │
│                                                             │
│  (1:N) One-to-Many Relationship                            │
│        One record in parent = Many records in child        │
│                                                             │
└─────────────────────────────────────────────────────────────┘
```

---

## Relationship Details

### 1️⃣ Users → Employees (Authentication)
```
Users.Id (PK)
  │
  └──────────────────────► Employees (authenticates user)
                           └─ User logs in with Email/Password
                           └─ System identifies associated Employee record
```

### 2️⃣ Employees → Departments (Organization)
```
Employees.Department (string)
  │
  └──────────────────────► Departments.Name
                           └─ Employee assigned to Department
                           └─ Used for grouping and reporting
```

### 3️⃣ Employees → AttendanceRecords (1:N)
```
Employees.EmployeeId (UK)
  │
  └──────────────────────► AttendanceRecords.EmployeeId (FK)
                           └─ One Employee has MANY Attendance Records
                           └─ One record per day per employee
                           └─ Tracks: TimeIn, TimeOut, Status, IsLate
```

### 4️⃣ Employees → LeaveRequests (1:N)
```
Employees.EmployeeId (UK)
  │
  └──────────────────────► LeaveRequests.EmployeeId (FK)
                           └─ One Employee has MANY Leave Requests
                           └─ Tracks: LeaveType, StartDate, EndDate, Status
                           └─ Status: Pending → Approved/Rejected
```

### 5️⃣ LeaveRequests → LeaveBalances (1:N)
```
LeaveRequests.EmployeeId (FK)
  │
  └──────────────────────► LeaveBalances.EmployeeId (FK)
                           └─ One Employee has MANY Leave Types
                           └─ Tracks: TotalDays, UsedDays, RemainingDays
                           └─ Updated when Leave Request approved
```

### 6️⃣ Employees → Payrolls (1:N)
```
Employees.EmployeeId (UK)
  │
  └──────────────────────► Payrolls.EmployeeId (FK)
                           └─ One Employee has MANY Payroll Records
                           └─ One record per month per employee
                           └─ Contains: BasicSalary, Allowances, Deductions, Tax, NetSalary
                           └─ Status: Pending → Approved → Paid
```

### 7️⃣ Payrolls → Deductions (1:N)
```
Payrolls.EmployeeId (FK)
  │
  └──────────────────────► Deductions.EmployeeId (FK)
                           └─ One Employee has MANY Deductions
                           └─ Separate from Payroll for flexibility
                           └─ Types: Tax, Insurance, Loan, Advance, Other
                           └─ Deductions included in Payroll calculation
```

### 8️⃣ Departments → Budgets (1:N)
```
Departments.Name
  │
  └──────────────────────► Budgets.DepartmentName (string ref)
                           └─ One Department has MANY Budgets
                           └─ One budget per fiscal year per department
                           └─ Tracks: AllocatedAmount, SpentAmount
                           └─ Status: Active, Frozen, Closed
```

### 9️⃣ Budgets → Transactions (1:N)
```
Budgets.Id (PK)
  │
  └──────────────────────► Transactions (related)
                           └─ Budget expenses tracked in Transactions
                           └─ Transactions.Amount deducted from Budget.SpentAmount
                           └─ Types: Income, Expense, Transfer
                           └─ Status: Pending → Approved → Completed/Cancelled
```

### 🔟 Employees → Documents (1:N)
```
Employees.EmployeeId (UK)
  │
  └──────────────────────► Documents.UploadedBy
                           └─ Employee can upload MANY Documents
                           └─ Stores: FileName, FileType, DocumentType
                           └─ Used for: Certificates, Contracts, etc.
```

### 1️⃣1️⃣ ActivityLogs → All Tables (Audit Trail)
```
ActivityLogs.PerformedBy
  │
  ├──────────────────────► Audits Employees operations
  ├──────────────────────► Audits Payroll operations
  ├──────────────────────► Audits LeaveRequest operations
  ├──────────────────────► Audits Department operations
  └──────────────────────► Audits all other operations
                           └─ Tracks: ActionType, Timestamp, Details
                           └─ For compliance and audit trail
```

---

## Data Flow Example: Employee Leave Request

```
Step 1: Employee logs in
  Users.Email + Users.PasswordHash
    ↓
  Identifies → Employees.EmployeeId

Step 2: Employee submits leave request
  LeaveRequests.EmployeeId ← Employees.EmployeeId
  LeaveRequests.LeaveType ← "Annual Leave"
  LeaveRequests.Status ← "Pending"

Step 3: Manager approves leave
  LeaveRequests.Status ← "Approved"
  LeaveRequests.ApprovedBy ← Manager Name
  LeaveRequests.ApprovalDate ← Today

Step 4: System updates leave balance
  LeaveBalances.UsedDays += (EndDate - StartDate + 1)
  LeaveBalances.RemainingDays = TotalDays - UsedDays

Step 5: Attendance marked as "On Leave"
  AttendanceRecords.Status ← "On Leave"
  AttendanceRecords.EmployeeId ← Employees.EmployeeId
  AttendanceRecords.AttendanceDate ← Leave dates

Step 6: Audit trail recorded
  ActivityLogs.ActionType ← "LeaveApproved"
  ActivityLogs.PerformedBy ← Manager Name
  ActivityLogs.Timestamp ← Approval time
  ActivityLogs.Details ← Leave details
```

---

## Data Flow Example: Payroll Processing

```
Step 1: Collect employee data
  Employees.EmployeeId
  Employees.FirstName + LastName
  Employees.Department

Step 2: Create payroll record
  Payrolls.EmployeeId ← Employees.EmployeeId
  Payrolls.EmployeeName ← Employees.FirstName + LastName
  Payrolls.PayrollPeriod ← "2025-01"
  Payrolls.BasicSalary ← From HR system
  Payrolls.Allowances ← Calculated
  Payrolls.Status ← "Pending"

Step 3: Apply deductions
  Deductions.EmployeeId ← Employees.EmployeeId
  Deductions.Amount ← Tax, Insurance, Loan, etc.
  Payrolls.Deductions += Deductions.Amount
  Payrolls.Tax ← Calculated

Step 4: Calculate net salary
  Payrolls.NetSalary = BasicSalary + Allowances - Deductions - Tax

Step 5: Approve payroll
  Payrolls.Status ← "Approved"

Step 6: Process payment
  Payrolls.Status ← "Paid"
  Transactions.TransactionType ← "Expense"
  Transactions.Amount ← Payrolls.NetSalary
  Budgets.SpentAmount += Transactions.Amount

Step 7: Audit trail
  ActivityLogs.ActionType ← "PayrollProcessed"
  ActivityLogs.PerformedBy ← HR Manager
  ActivityLogs.Details ← Payroll details
```

---

## Quick Reference: All Connections

| From Table | To Table | Connection Type | Field | Relationship |
|-----------|----------|-----------------|-------|--------------|
| Users | Employees | Authentication | Email | N:1 |
| Employees | Departments | String Reference | Department | N:1 |
| Employees | AttendanceRecords | Foreign Key | EmployeeId | 1:N |
| Employees | LeaveRequests | Foreign Key | EmployeeId | 1:N |
| Employees | LeaveBalances | Foreign Key | EmployeeId | 1:N |
| Employees | Payrolls | Foreign Key | EmployeeId | 1:N |
| Employees | Deductions | Foreign Key | EmployeeId | 1:N |
| Employees | Documents | String Reference | UploadedBy | 1:N |
| LeaveRequests | LeaveBalances | Foreign Key | EmployeeId | N:1 |
| Departments | Budgets | String Reference | DepartmentName | 1:N |
| Budgets | Transactions | Related | Category | 1:N |
| Payrolls | Deductions | Foreign Key | EmployeeId | 1:N |
| ActivityLogs | All Tables | Audit Trail | PerformedBy | N:N |

---

## Connection Summary

```
Total Entities: 14
Total Relationships: 13
Primary Keys: 14
Foreign Keys: 8
String References: 3
Audit Connections: 1 (ActivityLogs)
Independent Entities: 2 (Notes, Skills)
```

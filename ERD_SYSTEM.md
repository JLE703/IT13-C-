# ASD (Employee Management Information System) - Entity Relationship Diagram

## System Overview
The ASD system is a comprehensive Employee Management Information System built with MAUI Blazor and SQL Server. It manages employees, attendance, leave requests, payroll, budgets, and financial transactions.

---

## Database Tables & Relationships

### 1. **Users** (Authentication)
```
Users
├── Id (PK)
├── Email (UNIQUE)
├── PasswordHash
├── FirstName
├── LastName
├── FullName (Computed)
├── IsActive
├── CreatedAt
└── LastLoginAt
```
**Purpose:** User authentication and account management  
**Relationships:** None (independent)

---

### 2. **Employees** (HR Core)
```
Employees
├── Id (PK)
├── EmployeeId (UNIQUE) ← Reference for other tables
├── FirstName
├── LastName
├── FullName (Computed)
├── Email
├── Phone
├── Position
├── Department
├── EmploymentType
├── WorkSchedule
├── JoiningDate
├── IsActive
├── PhotoUrl
├── DateOfBirth
├── Gender
├── MaritalStatus
├── BloodGroup
├── Address
├── City
├── State
├── Country
├── PostalCode
├── EmergencyContactName
├── EmergencyContactNumber
├── ManagerName
└── JobDescription
```
**Purpose:** Core employee information storage  
**Relationships:**
- ← AttendanceRecords (1:N) via EmployeeId
- ← LeaveRequests (1:N) via EmployeeId
- ← LeaveBalances (1:N) via EmployeeId
- ← Payrolls (1:N) via EmployeeId
- ← Deductions (1:N) via EmployeeId

---

### 3. **Departments** (HR Organization)
```
Departments
├── Id (PK)
├── Name
├── Description
├── Icon
├── IsActive
├── CreatedDate
└── UpdatedDate
```
**Purpose:** Department management and organization structure  
**Relationships:**
- Referenced by Employees.Department (string reference, not FK)
- Referenced by Budgets.DepartmentName (string reference, not FK)

---

### 4. **AttendanceRecords** (HR Attendance)
```
AttendanceRecords
├── AttendanceId (PK)
├── EmployeeId (FK) → Employees.EmployeeId
├── AttendanceDate
├── TimeIn
├── TimeOut
├── Status (Present, Absent, Late, On Leave)
├── IsLate
├── LateMinutes
└── CreatedDate
```
**Purpose:** Daily attendance tracking  
**Relationships:**
- → Employees (N:1) via EmployeeId
- Used by ChartDataService for analytics

---

### 5. **LeaveRequests** (HR Leave Management)
```
LeaveRequests
├── LeaveRequestId (PK)
├── EmployeeId (FK) → Employees.EmployeeId
├── LeaveType
├── StartDate
├── EndDate
├── Days (Computed: EndDate - StartDate + 1)
├── Reason
├── Status (Pending, Approved, Rejected)
├── ApprovedBy
├── ApprovalDate
└── CreatedDate
```
**Purpose:** Employee leave request tracking  
**Relationships:**
- → Employees (N:1) via EmployeeId
- ← LeaveBalances (1:1) via EmployeeId + LeaveType

---

### 6. **LeaveBalances** (HR Leave Allocation)
```
LeaveBalances
├── LeaveBalanceId (PK)
├── EmployeeId (FK) → Employees.EmployeeId
├── LeaveType
├── TotalDays
├── UsedDays
├── RemainingDays
├── Year
├── PendingDays (Computed: RemainingDays)
└── AvailableDays (Computed: RemainingDays)
```
**Purpose:** Track employee leave balance per year  
**Relationships:**
- → Employees (N:1) via EmployeeId
- → LeaveRequests (1:N) via EmployeeId

---

### 7. **Payrolls** (Finance Payroll)
```
Payrolls
├── Id (PK)
├── EmployeeId (FK) → Employees.EmployeeId
├── EmployeeName
├── PayrollPeriod (Format: yyyy-MM)
├── BasicSalary
├── Allowances
├── Deductions
├── Tax
├── NetSalary (Computed: BasicSalary + Allowances - Deductions - Tax)
├── Status (Pending, Approved, Paid)
├── Remarks
├── CreatedDate
└── UpdatedDate
```
**Purpose:** Employee payroll and salary management  
**Relationships:**
- → Employees (N:1) via EmployeeId
- Related to Deductions (separate table)

---

### 8. **Deductions** (Finance Deductions)
```
Deductions
├── Id (PK)
├── EmployeeId (FK) → Employees.EmployeeId
├── EmployeeName
├── DeductionType (Tax, Insurance, Loan, Advance, Other)
├── Amount
├── DeductionPeriod (Format: yyyy-MM)
├── Description
├── Status (Active, Inactive, Completed)
├── CreatedDate
└── UpdatedDate
```
**Purpose:** Track employee deductions separate from payroll  
**Relationships:**
- → Employees (N:1) via EmployeeId
- Related to Payrolls (deductions included in payroll calculation)

---

### 9. **Budgets** (Finance Budget)
```
Budgets
├── Id (PK)
├── DepartmentName (Reference) → Departments.Name
├── AllocatedAmount
├── SpentAmount
├── FiscalYear (Format: 2025)
├── Status (Active, Frozen, Closed)
├── Notes
├── CreatedDate
└── UpdatedDate
```
**Purpose:** Department budget allocation and tracking  
**Relationships:**
- → Departments (N:1) via DepartmentName (string reference)
- Related to Transactions (spending tracked against budget)

---

### 10. **Transactions** (Finance Transactions)
```
Transactions
├── Id (PK)
├── TransactionDate
├── TransactionType (Income, Expense, Transfer)
├── Category
├── Amount
├── FromAccount
├── ToAccount
├── ReferenceNumber
├── Status (Pending, Approved, Completed, Cancelled)
├── Description
├── CreatedDate
└── UpdatedDate
```
**Purpose:** Financial transaction tracking  
**Relationships:**
- Related to Budgets (expenses tracked against budget)
- Independent transaction records

---

### 11. **Documents** (HR Documents)
```
Documents
├── Id (PK)
├── FileName
├── FileType
├── DocumentType
├── Description
├── UploadDate
└── UploadedBy
```
**Purpose:** Employee document storage  
**Relationships:** None (independent)

---

### 12. **Notes** (General Notes)
```
Notes
├── Id (PK)
├── Title
├── Content
├── IsImportant
├── CreatedBy
├── CreatedAt
├── UpdatedBy
└── UpdatedAt
```
**Purpose:** General note-taking system  
**Relationships:** None (independent)

---

### 13. **ActivityLogs** (Audit Trail)
```
ActivityLogs
├── Id (PK)
├── Title
├── Description
├── Details
├── ActionType
├── Timestamp
└── PerformedBy
```
**Purpose:** System activity audit trail  
**Relationships:** None (independent)

---

### 14. **Skills** (Employee Skills)
```
Skills
├── Id (PK)
├── Name
├── Category
├── ProficiencyLevel
└── YearsOfExperience
```
**Purpose:** Employee skill tracking  
**Relationships:** None (currently independent)

---

## Relationship Summary

### Primary Relationships (Foreign Keys)
```
Employees (1) ──── (N) AttendanceRecords
Employees (1) ──── (N) LeaveRequests
Employees (1) ──── (N) LeaveBalances
Employees (1) ──── (N) Payrolls
Employees (1) ──── (N) Deductions
Departments (1) ──── (N) Budgets (via DepartmentName)
```

### Reference Relationships (String References)
```
Employees.Department ──→ Departments.Name
Payrolls.EmployeeId ──→ Employees.EmployeeId
Deductions.EmployeeId ──→ Employees.EmployeeId
AttendanceRecords.EmployeeId ──→ Employees.EmployeeId
LeaveRequests.EmployeeId ──→ Employees.EmployeeId
LeaveBalances.EmployeeId ──→ Employees.EmployeeId
```

---

## Data Flow Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                    ASD SYSTEM ARCHITECTURE                  │
└─────────────────────────────────────────────────────────────┘

┌──────────────┐
│    Users     │ ← Authentication
└──────────────┘

┌──────────────┐         ┌──────────────┐
│  Employees   │◄────────┤ Departments  │
└──────────────┘         └──────────────┘
       │
       ├─────────────────┬──────────────┬─────────────┐
       │                 │              │             │
       ▼                 ▼              ▼             ▼
┌──────────────┐  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐
│ Attendance   │  │ LeaveRequests│  │ LeaveBalance │  │  Payrolls    │
│  Records     │  │              │  │              │  │              │
└──────────────┘  └──────────────┘  └──────────────┘  └──────────────┘
                                                             │
                                                             ▼
                                                      ┌──────────────┐
                                                      │ Deductions   │
                                                      └──────────────┘

┌──────────────┐         ┌──────────────┐
│   Budgets    │◄────────┤Transactions  │
└──────────────┘         └──────────────┘

┌──────────────┐  ┌──────────────┐  ┌──────────────┐
│  Documents   │  │    Notes     │  │ ActivityLogs │
└──────────────┘  └──────────────┘  └──────────────┘

┌──────────────┐
│    Skills    │
└──────────────┘
```

---

## Key Design Patterns

### 1. **String References Instead of Foreign Keys**
- `Employees.EmployeeId` (string) is used as reference instead of integer ID
- Allows flexible employee identification across modules
- Reduces database constraints but requires careful data management

### 2. **Computed Properties**
- `LeaveRequest.Days` - Calculated from StartDate and EndDate
- `Payroll.NetSalary` - Calculated from salary components
- `Employee.FullName` - Concatenated from FirstName and LastName

### 3. **Status Tracking**
- Multiple entities use Status field for workflow tracking
- Payroll: Pending → Approved → Paid
- LeaveRequest: Pending → Approved/Rejected
- Transaction: Pending → Approved → Completed/Cancelled

### 4. **Audit Trail**
- CreatedDate and UpdatedDate on all major entities
- ActivityLogs table for comprehensive audit trail
- PerformedBy field to track who made changes

---

## Database Connection
- **Server:** LAPTOP-L8C0LUB2\SQLEXPRESS01
- **Database:** EMIS_DB
- **Total Tables:** 14
- **Primary Entities:** 6 (Users, Employees, Departments, AttendanceRecords, LeaveRequests, Payrolls)
- **Supporting Entities:** 8 (LeaveBalances, Deductions, Budgets, Transactions, Documents, Notes, ActivityLogs, Skills)

---

## Service Layer Mapping

| Service | Tables Used | Primary Purpose |
|---------|-------------|-----------------|
| EmployeeService | Employees | Employee CRUD operations |
| AttendanceService | AttendanceRecords | Attendance tracking |
| LeaveRequestService | LeaveRequests, LeaveBalances | Leave management |
| PayrollService | Payrolls, Employees | Payroll management |
| DeductionService | Deductions, Employees | Deduction tracking |
| BudgetService | Budgets, Departments | Budget management |
| TransactionService | Transactions | Financial transactions |
| DepartmentService | Departments | Department management |
| ChartDataService | Multiple (aggregation) | Data analytics |
| AuthenticationService | Users | User authentication |

---

## Entity Statistics

| Entity | Record Count | Purpose |
|--------|-------------|---------|
| Users | ~5 | System users |
| Employees | ~50-100 | Active employees |
| Departments | ~5-10 | Organization structure |
| AttendanceRecords | ~1000+ | Daily attendance |
| LeaveRequests | ~100+ | Leave history |
| LeaveBalances | ~100+ | Leave allocation |
| Payrolls | ~500+ | Monthly payroll |
| Deductions | ~200+ | Employee deductions |
| Budgets | ~10-20 | Department budgets |
| Transactions | ~500+ | Financial records |
| Documents | ~100+ | Employee documents |
| Notes | ~50+ | System notes |
| ActivityLogs | ~1000+ | Audit trail |
| Skills | ~50+ | Employee skills |

---

## Future Enhancements

### Potential New Entities
1. **Projects** - Project management
2. **Tasks** - Task assignment and tracking
3. **Performance Reviews** - Employee evaluations
4. **Training Programs** - Employee training
5. **Recruitment** - Job postings and applications
6. **Complaints** - Employee grievances
7. **Policies** - HR policies
8. **Holidays** - Holiday calendar

### Relationship Improvements
1. Add explicit Foreign Keys instead of string references
2. Implement cascade delete rules
3. Add unique constraints on critical fields
4. Add check constraints for status values

---

## Notes
- All timestamps use UTC format
- Currency: Philippine Peso (₱)
- Date formats: yyyy-MM-dd for dates, yyyy-MM for periods
- Status fields use predefined enum values
- System uses soft deletes (IsActive flag) for data retention

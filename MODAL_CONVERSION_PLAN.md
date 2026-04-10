# Complete Modal Conversion Plan

## Goal
Convert all separate form pages to inline modals - no page navigation for forms.

## Conversion List

### Phase 1: Finance Module (High Priority)

#### Payroll (`/finance/payroll`)
- ✅ New Payroll - Already modal
- ❌ View Details (`/finance/payroll/{id}`) → Convert to View Modal
- ❌ Edit Payroll (`/finance/payroll/edit/{id}`) → Convert to Edit Modal
- **Actions:** Add View & Edit modals to Payroll.razor, delete PayrollDetails.razor & EditPayroll.razor

#### Budget (`/finance/budget`)
- ❌ Add Budget (`/finance/budget/add`) → Convert to Add Modal
- ❌ Edit Budget (`/finance/budget/edit/{id}`) → Convert to Edit Modal
- **Actions:** Add Add & Edit modals to Budget.razor, delete AddBudget.razor & EditBudget.razor

#### Transactions (`/finance/transactions`)
- ❌ New Transaction (`/finance/transactions/new`) → Convert to Add Modal
- ❌ Edit Transaction (`/finance/transactions/edit/{id}`) → Convert to Edit Modal
- **Actions:** Add New & Edit modals to Transactions.razor, delete NewTransaction.razor & EditTransaction.razor

### Phase 2: Employee Management

#### Records (`/employee/records`)
- ❌ Create User (`/admin/create-user`) → Convert to Create Modal
- ❌ Edit Employee (`/employee/edit/{id}`) → Convert to Edit Modal
- ❌ View Employee (`/employee/details/{id}`) → Convert to View Modal
- **Actions:** Add Create/Edit/View modals to Records.razor, delete CreateUser.razor, EditEmployee.razor, EmployeeDetails.razor

#### Departments (`/employee/departments`)
- ✅ Add Department - Already modal
- ❌ Edit Department → Convert to Edit Modal
- **Actions:** Add Edit modal to Departments.razor

### Phase 3: Other Areas

#### Attendance
- Check for any edit forms that navigate to separate pages

#### Leave Requests
- Check for any forms that navigate to separate pages

## Implementation Strategy

1. For each page, add modal HTML at bottom of parent page
2. Add modal show/hide boolean variables
3. Add Open/Close modal methods
4. Convert form logic from separate page to modal @code section
5. Update button clicks to open modal instead of navigate
6. Delete old separate page files
7. Test each conversion before moving to next

## Files to Delete After Conversion
- `/Pages/Finance/PayrollDetails.razor`
- `/Pages/Finance/EditPayroll.razor`
- `/Pages/Finance/NewPayroll.razor` (already integrated)
- `/Pages/Finance/AddBudget.razor`
- `/Pages/Finance/EditBudget.razor`
- `/Pages/Finance/NewTransaction.razor`
- `/Pages/Finance/EditTransaction.razor`
- `/Pages/CreateUser.razor`
- `/Pages/Employee/EditEmployee.razor`
- `/Pages/Employee/EmployeeDetails.razor`

## Estimated Changes
- ~10 parent pages to modify
- ~10 separate page files to delete
- ~20-30 modal implementations to add

## Current Status
Starting Phase 1: Finance Payroll View & Edit modals...

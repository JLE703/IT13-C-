# Hybrid Modal Conversion Plan

## Approach
Convert SIMPLE forms to modals, keep COMPLEX forms as separate pages.

## To Convert to Modals

### 1. **Payroll View Details** 
- Location: Payroll.razor
- Action: Add view modal to display payroll details
- Keep: Edit as separate page (complex calculations)

### 2. **Budget Management**
- Location: Budget.razor  
- Actions: Add Budget modal, Edit Budget modal
- Delete: AddBudget.razor, EditBudget.razor files

### 3. **Transaction Management**
- Location: Transactions.razor
- Actions: New Transaction modal, Edit Transaction modal  
- Delete: NewTransaction.razor, EditTransaction.razor files

### 4. **Department Edit**
- Location: Departments.razor
- Action: Add Edit Department modal
- Already has: Add Department modal

## To Keep as Separate Pages

### 1. **Create User**
- Keep: `/admin/create-user`
- Reason: 2-step process, complex validations, better UX as page

### 2. **Edit Employee**
- Keep: `/employee/edit/{id}`
- Reason: 15+ fields, multiple sections, too large for modal

### 3. **Employee Details**  
- Keep: `/employee/details/{id}`
- Reason: Comprehensive view with tabs, better as dedicated page

### 4. **Payroll Edit**
- Keep: `/finance/payroll/edit/{id}`
- Reason: Complex salary calculations, deductions, better as page

## Implementation Steps

1. ✅ User Management - Already done
2. ✅ Department Add - Already done
3. 🔄 Payroll View modal
4. 🔄 Budget Add/Edit modals
5. 🔄 Transaction Add/Edit modals
6. 🔄 Department Edit modal
7. ✅ Test all conversions

## Files to Delete After
- AddBudget.razor
- EditBudget.razor
- NewTransaction.razor
- EditTransaction.razor
- PayrollDetails.razor

## Files to Keep
- CreateUser.razor
- EditEmployee.razor
- EmployeeDetails.razor
- EditPayroll.razor

## Status
Starting implementation...

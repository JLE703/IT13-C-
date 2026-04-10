-- Export all data from EMIS_DB for migration to MonsterASP.NET
-- Run this against your local EMIS_DB database

SET NOCOUNT ON;

-- 1. Export Departments
SELECT * FROM Departments;

-- 2. Export Users
SELECT * FROM Users;

-- 3. Export Employees
SELECT * FROM Employees;

-- 4. Export AttendanceRecords
SELECT * FROM AttendanceRecords;

-- 5. Export LeaveRequests
SELECT * FROM LeaveRequests;

-- 6. Export LeaveBalances
SELECT * FROM LeaveBalances;

-- 7. Export Payrolls
SELECT * FROM Payrolls;

-- 8. Export Budgets
SELECT * FROM Budgets;

-- 9. Export Transactions
SELECT * FROM Transactions;

-- 10. Export Cashiers
SELECT * FROM Cashiers;

-- 11. Export CashierTransactions
SELECT * FROM CashierTransactions;

-- 12. Export CashierReconciliations
SELECT * FROM CashierReconciliations;

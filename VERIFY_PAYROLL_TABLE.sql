-- Verify Payroll table exists and show its structure
SELECT 
    TABLE_NAME,
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Payrolls'
ORDER BY ORDINAL_POSITION;

-- Show table count
SELECT COUNT(*) as PayrollRecordCount FROM Payrolls;

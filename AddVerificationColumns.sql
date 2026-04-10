-- Add IsVerified and VerifiedDate columns to AttendanceRecords table
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'AttendanceRecords' AND COLUMN_NAME = 'IsVerified')
BEGIN
    ALTER TABLE [AttendanceRecords]
    ADD [IsVerified] bit NOT NULL DEFAULT 0;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'AttendanceRecords' AND COLUMN_NAME = 'VerifiedDate')
BEGIN
    ALTER TABLE [AttendanceRecords]
    ADD [VerifiedDate] datetime2 NULL;
END

PRINT 'Columns added successfully!';

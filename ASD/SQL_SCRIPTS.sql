-- EMIS Database SQL Scripts
-- Use these scripts in SQL Server Management Studio
-- NOTE: Run this AFTER the Entity Framework migrations have created the tables

USE EMIS_DB;
GO

-- ============================================
-- SAMPLE DATA INSERTION
-- ============================================

-- Insert sample employees (10 employees across different departments)
INSERT INTO Employees (EmployeeId, FirstName, LastName, Email, Phone, Position, Department, EmploymentType, WorkSchedule, JoiningDate, PhotoUrl, Gender, MaritalStatus, BloodGroup, Address, City, State, Country, PostalCode, EmergencyContactName, EmergencyContactNumber, ManagerName, JobDescription, IsActive)
VALUES 
('EMP001', 'John', 'Doe', 'john.doe@company.com', '+1-555-0101', 'Senior Developer', 'IT', 'Full-time', '9AM-5PM', '2022-01-15', 'https://via.placeholder.com/150', 'Male', 'Married', 'O+', '123 Main St', 'New York', 'NY', 'USA', '10001', 'Jane Doe', '+1-555-0102', 'Mike Johnson', 'Develop and maintain software applications', 1),
('EMP002', 'Jane', 'Smith', 'jane.smith@company.com', '+1-555-0103', 'HR Manager', 'Human Resources', 'Full-time', '9AM-5PM', '2021-06-20', 'https://via.placeholder.com/150', 'Female', 'Single', 'A+', '456 Oak Ave', 'Los Angeles', 'CA', 'USA', '90001', 'John Smith', '+1-555-0104', 'Sarah Wilson', 'Manage HR operations and employee relations', 1),
('EMP003', 'Mike', 'Johnson', 'mike.johnson@company.com', '+1-555-0105', 'Finance Manager', 'Finance', 'Full-time', '9AM-5PM', '2020-03-10', 'https://via.placeholder.com/150', 'Male', 'Married', 'B+', '789 Pine Rd', 'Chicago', 'IL', 'USA', '60601', 'Emily Johnson', '+1-555-0106', 'Robert Brown', 'Manage financial operations and budgets', 1),
('EMP004', 'Sarah', 'Williams', 'sarah.williams@company.com', '+1-555-0107', 'Marketing Manager', 'Marketing', 'Full-time', '9AM-5PM', '2021-08-05', 'https://via.placeholder.com/150', 'Female', 'Married', 'B-', '321 Elm St', 'Houston', 'TX', 'USA', '77001', 'David Williams', '+1-555-0108', 'Lisa Anderson', 'Lead marketing campaigns and strategy', 1),
('EMP005', 'David', 'Brown', 'david.brown@company.com', '+1-555-0109', 'Operations Manager', 'Operations', 'Full-time', '9AM-5PM', '2020-11-12', 'https://via.placeholder.com/150', 'Male', 'Single', 'AB+', '654 Oak St', 'Phoenix', 'AZ', 'USA', '85001', 'Michael Brown', '+1-555-0110', 'James Wilson', 'Oversee daily operations and logistics', 1),
('EMP006', 'Emily', 'Davis', 'emily.davis@company.com', '+1-555-0111', 'Junior Developer', 'IT', 'Full-time', '9AM-5PM', '2023-02-01', 'https://via.placeholder.com/150', 'Female', 'Single', 'O-', '987 Pine Ave', 'Philadelphia', 'PA', 'USA', '19101', 'Robert Davis', '+1-555-0112', 'John Doe', 'Develop web applications and features', 1),
('EMP007', 'Robert', 'Wilson', 'robert.wilson@company.com', '+1-555-0113', 'Accountant', 'Finance', 'Full-time', '9AM-5PM', '2021-05-18', 'https://via.placeholder.com/150', 'Male', 'Married', 'A+', '159 Maple Rd', 'San Antonio', 'TX', 'USA', '78201', 'Patricia Wilson', '+1-555-0114', 'Mike Johnson', 'Handle accounting and financial records', 1),
('EMP008', 'Lisa', 'Anderson', 'lisa.anderson@company.com', '+1-555-0115', 'HR Specialist', 'Human Resources', 'Full-time', '9AM-5PM', '2022-03-22', 'https://via.placeholder.com/150', 'Female', 'Single', 'AB-', '753 Cedar Ln', 'San Diego', 'CA', 'USA', '92101', 'Thomas Anderson', '+1-555-0116', 'Jane Smith', 'Recruit and onboard new employees', 1),
('EMP009', 'James', 'Taylor', 'james.taylor@company.com', '+1-555-0117', 'Content Writer', 'Marketing', 'Full-time', '9AM-5PM', '2023-01-10', 'https://via.placeholder.com/150', 'Male', 'Single', 'B+', '456 Birch St', 'Dallas', 'TX', 'USA', '75201', 'Charles Taylor', '+1-555-0118', 'Sarah Williams', 'Create marketing content and campaigns', 1),
('EMP010', 'Patricia', 'Martinez', 'patricia.martinez@company.com', '+1-555-0119', 'Operations Coordinator', 'Operations', 'Full-time', '9AM-5PM', '2022-07-15', 'https://via.placeholder.com/150', 'Female', 'Married', 'O+', '852 Spruce Ave', 'Austin', 'TX', 'USA', '78701', 'Carlos Martinez', '+1-555-0120', 'David Brown', 'Coordinate operational activities', 1);

GO

-- Insert sample attendance records (7 days of data)
INSERT INTO AttendanceRecords (EmployeeId, AttendanceDate, TimeIn, TimeOut, Status, IsLate, LateMinutes)
VALUES 
('EMP001', CAST(GETDATE() AS DATE), '08:55', '17:30', 'Present', 0, 0),
('EMP002', CAST(GETDATE() AS DATE), '09:05', '17:45', 'Present', 1, 5),
('EMP003', CAST(GETDATE() AS DATE), '09:00', '17:00', 'Present', 0, 0),
('EMP004', CAST(GETDATE() AS DATE), '08:50', '17:15', 'Present', 0, 0),
('EMP005', CAST(GETDATE() AS DATE), '09:30', '18:00', 'Present', 1, 30),
('EMP006', CAST(GETDATE() AS DATE), '09:00', '17:30', 'Present', 0, 0),
('EMP007', CAST(GETDATE() AS DATE), '08:45', '17:00', 'Present', 0, 0),
('EMP008', CAST(GETDATE() AS DATE), '09:15', '17:45', 'Present', 1, 15),
('EMP009', CAST(GETDATE() AS DATE), '09:00', '17:30', 'Present', 0, 0),
('EMP010', CAST(GETDATE() AS DATE), '08:55', '17:15', 'Present', 0, 0);

GO

-- ============================================
-- USEFUL QUERIES
-- ============================================

-- Get all employees
SELECT * FROM Employees;

-- Get employees by department
SELECT * FROM Employees WHERE Department = 'IT';

-- Get attendance for today
SELECT e.FirstName, e.LastName, a.TimeIn, a.TimeOut, a.Status
FROM Employees e
JOIN AttendanceRecords a ON e.EmployeeId = a.EmployeeId
WHERE CAST(a.AttendanceDate AS DATE) = CAST(GETDATE() AS DATE);

-- Get late arrivals
SELECT e.FirstName, e.LastName, a.TimeIn, a.LateMinutes
FROM Employees e
JOIN AttendanceRecords a ON e.EmployeeId = a.EmployeeId
WHERE a.IsLate = 1 AND CAST(a.AttendanceDate AS DATE) = CAST(GETDATE() AS DATE);

-- Count employees by department
SELECT Department, COUNT(*) as EmployeeCount
FROM Employees
GROUP BY Department;

-- Get employee details with attendance summary
SELECT 
    e.EmployeeId,
    e.FirstName,
    e.LastName,
    e.Department,
    COUNT(a.AttendanceId) as TotalDaysWorked,
    SUM(CASE WHEN a.IsLate = 1 THEN 1 ELSE 0 END) as LateArrivals
FROM Employees e
LEFT JOIN AttendanceRecords a ON e.EmployeeId = a.EmployeeId
GROUP BY e.EmployeeId, e.FirstName, e.LastName, e.Department;

GO

-- ============================================
-- CLEANUP (Use with caution!)
-- ============================================

-- Delete all attendance records
-- DELETE FROM AttendanceRecords;

-- Delete all employees
-- DELETE FROM Employees;

-- Drop entire database
-- DROP DATABASE EMIS_DB;

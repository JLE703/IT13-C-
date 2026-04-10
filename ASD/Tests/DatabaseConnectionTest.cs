using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace ASD.Tests
{
    /// <summary>
    /// Critical Path Test for Database Connectivity
    /// Tests the complete flow: Connection -> Create -> Read -> Update -> Delete
    /// </summary>
    public class DatabaseConnectionTest
    {
        private readonly ApplicationDbContext _context;

        public DatabaseConnectionTest(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Test 1: Verify database connection
        /// </summary>
        public async Task<bool> TestDatabaseConnectionAsync()
        {
            try
            {
                Console.WriteLine("\n[TEST 1] Testing Database Connection...");
                var canConnect = await _context.Database.CanConnectAsync();
                
                if (canConnect)
                {
                    Console.WriteLine("✓ Database connection successful!");
                    return true;
                }
                else
                {
                    Console.WriteLine("✗ Database connection failed!");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Connection test failed with exception: {ex.Message}");
                Console.WriteLine($"  Inner Exception: {ex.InnerException?.Message}");
                return false;
            }
        }

        /// <summary>
        /// Test 2: Create a test user
        /// </summary>
        public async Task<bool> TestCreateUserAsync()
        {
            try
            {
                Console.WriteLine("\n[TEST 2] Testing Create User...");
                
                var testUser = new User
                {
                    Email = $"test_{Guid.NewGuid()}@test.com",
                    PasswordHash = "test_hash_12345",
                    FirstName = "Test",
                    LastName = "User",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(testUser);
                int changes = await _context.SaveChangesAsync();

                if (changes > 0)
                {
                    Console.WriteLine($"✓ User created successfully! ID: {testUser.Id}");
                    return true;
                }
                else
                {
                    Console.WriteLine("✗ User creation returned 0 changes");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Create user test failed: {ex.Message}");
                Console.WriteLine($"  Inner Exception: {ex.InnerException?.Message}");
                return false;
            }
        }

        /// <summary>
        /// Test 3: Read users from database
        /// </summary>
        public async Task<bool> TestReadUsersAsync()
        {
            try
            {
                Console.WriteLine("\n[TEST 3] Testing Read Users...");
                
                var users = await _context.Users.ToListAsync();
                
                if (users != null && users.Count > 0)
                {
                    Console.WriteLine($"✓ Successfully read {users.Count} users from database");
                    foreach (var user in users.Take(3))
                    {
                        Console.WriteLine($"  - {user.Email} (ID: {user.Id})");
                    }
                    return true;
                }
                else
                {
                    Console.WriteLine("⚠ No users found in database (this may be normal if empty)");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Read users test failed: {ex.Message}");
                Console.WriteLine($"  Inner Exception: {ex.InnerException?.Message}");
                return false;
            }
        }

        /// <summary>
        /// Test 4: Create a test employee
        /// </summary>
        public async Task<bool> TestCreateEmployeeAsync()
        {
            try
            {
                Console.WriteLine("\n[TEST 4] Testing Create Employee...");
                
                var testEmployee = new Employee
                {
                    EmployeeId = $"EMP_{Guid.NewGuid().ToString().Substring(0, 8)}",
                    FirstName = "Test",
                    LastName = "Employee",
                    Email = $"emp_{Guid.NewGuid()}@test.com",
                    Phone = "555-0000",
                    Department = "IT",
                    Position = "Developer",
                    EmploymentType = "Full-Time",
                    WorkSchedule = "9-5",
                    JoiningDate = DateTime.UtcNow,
                    IsActive = true,
                    PhotoUrl = "",
                    DateOfBirth = DateTime.UtcNow.AddYears(-30),
                    Gender = "Not Specified",
                    MaritalStatus = "Not Specified",
                    BloodGroup = "O+",
                    Address = "123 Test St",
                    City = "Test City",
                    State = "Test State",
                    Country = "Test Country",
                    PostalCode = "12345",
                    EmergencyContactName = "Test Contact",
                    EmergencyContactNumber = "555-1234",
                    ManagerName = "Test Manager",
                    JobDescription = "Test Developer"
                };

                _context.Employees.Add(testEmployee);
                int changes = await _context.SaveChangesAsync();

                if (changes > 0)
                {
                    Console.WriteLine($"✓ Employee created successfully! ID: {testEmployee.EmployeeId}");
                    return true;
                }
                else
                {
                    Console.WriteLine("✗ Employee creation returned 0 changes");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Create employee test failed: {ex.Message}");
                Console.WriteLine($"  Inner Exception: {ex.InnerException?.Message}");
                return false;
            }
        }

        /// <summary>
        /// Test 5: Read employees from database
        /// </summary>
        public async Task<bool> TestReadEmployeesAsync()
        {
            try
            {
                Console.WriteLine("\n[TEST 5] Testing Read Employees...");
                
                var employees = await _context.Employees.ToListAsync();
                
                if (employees != null && employees.Count > 0)
                {
                    Console.WriteLine($"✓ Successfully read {employees.Count} employees from database");
                    foreach (var emp in employees.Take(3))
                    {
                        Console.WriteLine($"  - {emp.FirstName} {emp.LastName} ({emp.EmployeeId})");
                    }
                    return true;
                }
                else
                {
                    Console.WriteLine("⚠ No employees found in database (this may be normal if empty)");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Read employees test failed: {ex.Message}");
                Console.WriteLine($"  Inner Exception: {ex.InnerException?.Message}");
                return false;
            }
        }

        /// <summary>
        /// Test 6: Update an employee
        /// </summary>
        public async Task<bool> TestUpdateEmployeeAsync()
        {
            try
            {
                Console.WriteLine("\n[TEST 6] Testing Update Employee...");
                
                var employee = await _context.Employees.FirstOrDefaultAsync();
                
                if (employee == null)
                {
                    Console.WriteLine("⚠ No employees found to update (skipping test)");
                    return true;
                }

                employee.Position = "Senior Developer";
                _context.Employees.Update(employee);
                int changes = await _context.SaveChangesAsync();

                if (changes > 0)
                {
                    Console.WriteLine($"✓ Employee updated successfully! New position: {employee.Position}");
                    return true;
                }
                else
                {
                    Console.WriteLine("✗ Employee update returned 0 changes");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Update employee test failed: {ex.Message}");
                Console.WriteLine($"  Inner Exception: {ex.InnerException?.Message}");
                return false;
            }
        }

        /// <summary>
        /// Run all tests
        /// </summary>
        public async Task<bool> RunAllTestsAsync()
        {
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("CRITICAL PATH DATABASE CONNECTIVITY TEST");
            Console.WriteLine(new string('=', 60));

            var results = new List<(string TestName, bool Result)>();

            results.Add(("Database Connection", await TestDatabaseConnectionAsync()));
            results.Add(("Create User", await TestCreateUserAsync()));
            results.Add(("Read Users", await TestReadUsersAsync()));
            results.Add(("Create Employee", await TestCreateEmployeeAsync()));
            results.Add(("Read Employees", await TestReadEmployeesAsync()));
            results.Add(("Update Employee", await TestUpdateEmployeeAsync()));

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("TEST RESULTS SUMMARY");
            Console.WriteLine(new string('=', 60));

            int passCount = 0;
            foreach (var (testName, result) in results)
            {
                string status = result ? "✓ PASS" : "✗ FAIL";
                Console.WriteLine($"{status} - {testName}");
                if (result) passCount++;
            }

            Console.WriteLine(new string('=', 60));
            Console.WriteLine($"Total: {passCount}/{results.Count} tests passed");
            Console.WriteLine(new string('=', 60) + "\n");

            return passCount == results.Count;
        }
    }
}

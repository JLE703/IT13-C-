using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public class DepartmentService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        private List<DepartmentInfo>? _cachedDepartments;
        private DateTime _cacheTime = DateTime.MinValue;
        private const int CACHE_DURATION_SECONDS = 30; // Cache for 30 seconds

        public DepartmentService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        /// <summary>
        /// Clear the cache
        /// </summary>
        public void ClearCache()
        {
            _cachedDepartments = null;
            _cacheTime = DateTime.MinValue;
            Console.WriteLine("[DEPARTMENT_SERVICE] Cache cleared");
        }

        /// <summary>
        /// Check if cache is still valid
        /// </summary>
        private bool IsCacheValid()
        {
            return _cachedDepartments != null && (DateTime.Now - _cacheTime).TotalSeconds < CACHE_DURATION_SECONDS;
        }

        /// <summary>
        /// Get all departments from database with employee counts (with caching)
        /// </summary>
        public async Task<List<DepartmentInfo>> GetAllDepartmentsAsync()
        {
            try
            {
                // Check cache first
                if (IsCacheValid())
                {
                    Console.WriteLine("[DEPARTMENT_SERVICE] Returning cached departments");
                    return _cachedDepartments ?? new List<DepartmentInfo>();
                }

                Console.WriteLine("[DEPARTMENT_SERVICE] Getting all departments from database...");

                using (var context = _contextFactory.CreateDbContext())
                {
                    // Get all departments from Department table
                    var departments = await context.Departments
                        .Where(d => d.IsActive)
                        .OrderBy(d => d.Name)
                        .ToListAsync();

                    Console.WriteLine($"[DEPARTMENT_SERVICE] Found {departments.Count} departments in database");

                    var departmentInfoList = new List<DepartmentInfo>();

                    foreach (var dept in departments)
                    {
                        // Count employees in this department
                        var employeeCount = await context.Employees
                            .Where(e => e.Department == dept.Name)
                            .CountAsync();

                        var activeCount = await context.Employees
                            .Where(e => e.Department == dept.Name && e.IsActive)
                            .CountAsync();

                        departmentInfoList.Add(new DepartmentInfo
                        {
                            Name = dept.Name,
                            Description = dept.Description,
                            Icon = dept.Icon,
                            EmployeeCount = employeeCount,
                            ActiveEmployeeCount = activeCount
                        });

                        Console.WriteLine($"[DEPARTMENT_SERVICE] Department: {dept.Name}, Total: {employeeCount}, Active: {activeCount}");
                    }

                    // Cache the results
                    _cachedDepartments = departmentInfoList;
                    _cacheTime = DateTime.Now;

                    Console.WriteLine($"[DEPARTMENT_SERVICE] Successfully loaded {departmentInfoList.Count} departments (cached)");
                    return departmentInfoList;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEPARTMENT_SERVICE] Error getting departments: {ex.Message}");
                Console.WriteLine($"[DEPARTMENT_SERVICE] Stack trace: {ex.StackTrace}");
                return new List<DepartmentInfo>();
            }
        }

        /// <summary>
        /// Get a specific department by name with employee details
        /// </summary>
        public async Task<DepartmentDetailInfo?> GetDepartmentByNameAsync(string departmentName)
        {
            try
            {
                Console.WriteLine($"[DEPARTMENT_SERVICE] Getting department: {departmentName}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    // Get department from database
                    var department = await context.Departments
                        .FirstOrDefaultAsync(d => d.Name == departmentName && d.IsActive);

                    if (department == null)
                    {
                        Console.WriteLine($"[DEPARTMENT_SERVICE] Department not found: {departmentName}");
                        return null;
                    }

                    // Get employees in this department
                    var employees = await context.Employees
                        .Where(e => e.Department == departmentName)
                        .OrderBy(e => e.LastName)
                        .ToListAsync();

                    var detail = new DepartmentDetailInfo
                    {
                        Name = department.Name,
                        Description = department.Description,
                        Icon = department.Icon,
                        Positions = department.Positions,
                        IsActive = department.IsActive,
                        TotalEmployees = employees.Count,
                        ActiveEmployees = employees.Count(e => e.IsActive),
                        InactiveEmployees = employees.Count(e => !e.IsActive),
                        Employees = employees
                    };

                    Console.WriteLine($"[DEPARTMENT_SERVICE] Retrieved {employees.Count} employees for {departmentName}");
                    return detail;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEPARTMENT_SERVICE] Error getting department {departmentName}: {ex.Message}");
                return null;
            }
        }


        /// <summary>
        /// Create a new department in database
        /// </summary>
        public async Task<bool> CreateDepartmentAsync(string name, string description, string icon, string? positions = null)
        {
            try
            {
                Console.WriteLine($"[DEPARTMENT_SERVICE] Creating department: {name}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    // Check if department already exists
                    var existing = await context.Departments
                        .FirstOrDefaultAsync(d => d.Name == name);

                    if (existing != null)
                    {
                        Console.WriteLine($"[DEPARTMENT_SERVICE] Department already exists: {name}");
                        return false;
                    }

                    var department = new Department
                    {
                        Name = name,
                        Description = description,
                        Icon = icon,
                        Positions = positions,
                        IsActive = true,
                        CreatedDate = DateTime.Now
                    };

                    context.Departments.Add(department);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[DEPARTMENT_SERVICE] Department created successfully: {name}");
                    
                    // Clear cache to force refresh
                    ClearCache();
                    
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEPARTMENT_SERVICE] Error creating department: {ex.Message}");
                Console.WriteLine($"[DEPARTMENT_SERVICE] Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// Delete a department from database
        /// </summary>
        public async Task<bool> DeleteDepartmentAsync(string departmentName)
        {
            try
            {
                Console.WriteLine($"[DEPARTMENT_SERVICE] Deleting department: {departmentName}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var department = await context.Departments
                        .FirstOrDefaultAsync(d => d.Name == departmentName);

                    if (department == null)
                    {
                        Console.WriteLine($"[DEPARTMENT_SERVICE] Department not found: {departmentName}");
                        return false;
                    }

                    context.Departments.Remove(department);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[DEPARTMENT_SERVICE] Department deleted successfully: {departmentName}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEPARTMENT_SERVICE] Error deleting department: {ex.Message}");
                Console.WriteLine($"[DEPARTMENT_SERVICE] Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// Update a department in database
        /// </summary>
        public async Task<bool> UpdateDepartmentAsync(string departmentName, string newDescription, string newIcon, string? newPositions = null, bool isActive = true)
        {
            try
            {
                Console.WriteLine($"[DEPARTMENT_SERVICE] Updating department: {departmentName}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var department = await context.Departments
                        .FirstOrDefaultAsync(d => d.Name == departmentName);

                    if (department == null)
                    {
                        Console.WriteLine($"[DEPARTMENT_SERVICE] Department not found: {departmentName}");
                        return false;
                    }

                    department.Description = newDescription;
                    department.Icon = newIcon;
                    department.Positions = newPositions;
                    department.IsActive = isActive;
                    department.UpdatedDate = DateTime.Now;

                    context.Departments.Update(department);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[DEPARTMENT_SERVICE] Department updated successfully: {departmentName}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEPARTMENT_SERVICE] Error updating department: {ex.Message}");
                Console.WriteLine($"[DEPARTMENT_SERVICE] Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// Get department statistics
        /// </summary>
        public async Task<DepartmentStatsInfo?> GetDepartmentStatsAsync(string departmentName)
        {
            try
            {
                Console.WriteLine($"[DEPARTMENT_SERVICE] Getting stats for department: {departmentName}");

                using (var context = _contextFactory.CreateDbContext())
                {
                    var employees = await context.Employees
                        .Where(e => e.Department == departmentName)
                        .ToListAsync();

                    if (employees.Count == 0)
                        return null;

                    var stats = new DepartmentStatsInfo
                    {
                        DepartmentName = departmentName,
                        TotalEmployees = employees.Count,
                        ActiveEmployees = employees.Count(e => e.IsActive),
                        InactiveEmployees = employees.Count(e => !e.IsActive),
                        FullTimeEmployees = employees.Count(e => e.EmploymentType == "Full-time"),
                        PartTimeEmployees = employees.Count(e => e.EmploymentType == "Part-time"),
                        ContractEmployees = employees.Count(e => e.EmploymentType == "Contract"),
                        TemporaryEmployees = employees.Count(e => e.EmploymentType == "Temporary")
                    };

                    Console.WriteLine($"[DEPARTMENT_SERVICE] Stats - Active: {stats.ActiveEmployees}, Inactive: {stats.InactiveEmployees}");
                    return stats;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEPARTMENT_SERVICE] Error getting stats: {ex.Message}");
                return null;
            }
        }
    }

    /// <summary>
    /// Department information for listing
    /// </summary>
    public class DepartmentInfo
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Icon { get; set; } = null!;
        public int EmployeeCount { get; set; }
        public int ActiveEmployeeCount { get; set; }
    }

    /// <summary>
    /// Detailed department information
    /// </summary>
    public class DepartmentDetailInfo
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Icon { get; set; } = null!;
        public string? Positions { get; set; }
        public bool IsActive { get; set; } = true;
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public int InactiveEmployees { get; set; }
        public List<Employee> Employees { get; set; } = new();
    }

    /// <summary>
    /// Department statistics
    /// </summary>
    public class DepartmentStatsInfo
    {
        public string DepartmentName { get; set; } = null!;
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public int InactiveEmployees { get; set; }
        public int FullTimeEmployees { get; set; }
        public int PartTimeEmployees { get; set; }
        public int ContractEmployees { get; set; }
        public int TemporaryEmployees { get; set; }
    }
}

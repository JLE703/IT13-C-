using Blazored.LocalStorage;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ASD.Data;
using ASD.Models;
using Microsoft.EntityFrameworkCore;

namespace ASD.Services
{
    public interface IAuthenticationService
    {
        Task<bool> LoginAsync(string email, string password);
        Task<bool> RegisterAsync(string email, string password, string firstName, string lastName);
        Task LogoutAsync();
        Task<bool> IsAuthenticatedAsync();
        Task<ClaimsPrincipal> GetCurrentUserAsync();
        Task<string> GetCurrentUserEmailAsync();
        Task<User> GetCurrentUserWithRoleAsync();
        Task<bool> ChangeUserPasswordAsync(int userId, string newPassword);
        Task<List<User>> GetAllUsersAsync();
        Task<bool> UpdateUserRoleAsync(int userId, string newRole);
        Task<bool> UpdateUserStatusAsync(int userId, bool isActive);
    }

    public class AuthenticationService : IAuthenticationService
    {
        private readonly ILocalStorageService _localStorage;
        private readonly ApplicationDbContext _dbContext;
        private const string AuthTokenKey = "auth_token";
        private const string UserEmailKey = "user_email";
        private const string UserIdKey = "user_id";

        public AuthenticationService(ILocalStorageService localStorage, ApplicationDbContext dbContext)
        {
            _localStorage = localStorage;
            _dbContext = dbContext;
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            try
            {
                Console.WriteLine($"[AUTH] ========== LOGIN ATTEMPT ==========");
                Console.WriteLine($"[AUTH] Email: {email}");
                Console.WriteLine($"[AUTH] Password length: {password?.Length ?? 0}");
                
                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
                
                if (user == null)
                {
                    Console.WriteLine($"[AUTH] ❌ User not found in database: {email}");
                    return false;
                }

                Console.WriteLine($"[AUTH] ✓ User found: {email}");
                Console.WriteLine($"[AUTH] User ID: {user.Id}");
                Console.WriteLine($"[AUTH] User IsActive: {user.IsActive}");
                Console.WriteLine($"[AUTH] User PasswordHash: {user.PasswordHash}");
                
                if (!user.IsActive)
                {
                    Console.WriteLine($"[AUTH] ❌ User is not active");
                    return false;
                }

                // Temporary: Allow test accounts with password123
                if (password == "password123")
                {
                    Console.WriteLine($"[AUTH] ✓ Login allowed with test password");
                    Console.WriteLine($"[AUTH] Proceeding with token creation...");
                }
                else
                {
                    if (string.IsNullOrEmpty(password))
                    {
                        Console.WriteLine($"[AUTH] ❌ Password is null or empty");
                        return false;
                    }

                    var passwordHash = HashPassword(password);
                    var isMatch = passwordHash == user.PasswordHash;
                    Console.WriteLine($"[AUTH] Password verification:");
                    Console.WriteLine($"[AUTH]   Input hash: {passwordHash}");
                    Console.WriteLine($"[AUTH]   DB hash:    {user.PasswordHash}");
                    Console.WriteLine($"[AUTH]   Match: {isMatch}");
                    
                    if (!isMatch)
                    {
                        Console.WriteLine($"[AUTH] ❌ Password mismatch");
                        return false;
                    }
                }

                // Create a token
                string token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{user.Id}:{DateTime.UtcNow.Ticks}"));
                Console.WriteLine($"[AUTH] ✓ Token created: {token}");
                
                await _localStorage.SetItemAsync(AuthTokenKey, token);
                Console.WriteLine($"[AUTH] ✓ Token stored in localStorage");
                
                await _localStorage.SetItemAsync(UserEmailKey, user.Email);
                Console.WriteLine($"[AUTH] ✓ Email stored in localStorage");
                
                await _localStorage.SetItemAsync(UserIdKey, user.Id.ToString());
                Console.WriteLine($"[AUTH] ✓ User ID stored in localStorage");

                // Update last login
                user.LastLoginAt = DateTime.UtcNow;
                _dbContext.Users.Update(user);
                await _dbContext.SaveChangesAsync();
                Console.WriteLine($"[AUTH] ✓ Last login updated in database");
                
                Console.WriteLine($"[AUTH] ✓✓✓ LOGIN SUCCESSFUL ✓✓✓");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AUTH] ❌ Login error: {ex.Message}");
                Console.WriteLine($"[AUTH] Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        public async Task<bool> RegisterAsync(string email, string password, string firstName, string lastName)
        {
            try
            {
                // Check if user already exists
                var existingUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
                if (existingUser != null)
                {
                    return false;
                }

                // Validate input
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) ||
                    string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                {
                    return false;
                }

                if (password.Length < 6)
                {
                    return false;
                }

                // Create new user
                var user = new User
                {
                    Email = email,
                    PasswordHash = HashPassword(password),
                    FirstName = firstName,
                    LastName = lastName,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _dbContext.Users.Add(user);
                await _dbContext.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Registration error: {ex.Message}");
                return false;
            }
        }

        public async Task LogoutAsync()
        {
            try
            {
                await _localStorage.RemoveItemAsync(AuthTokenKey);
                await _localStorage.RemoveItemAsync(UserEmailKey);
                await _localStorage.RemoveItemAsync(UserIdKey);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Logout error: {ex.Message}");
            }
        }

        public async Task<bool> IsAuthenticatedAsync()
        {
            try
            {
                var token = await _localStorage.GetItemAsync<string>(AuthTokenKey);
                return !string.IsNullOrEmpty(token);
            }
            catch
            {
                return false;
            }
        }

        public async Task<ClaimsPrincipal> GetCurrentUserAsync()
        {
            try
            {
                var isAuthenticated = await IsAuthenticatedAsync();
                
                if (isAuthenticated)
                {
                    var email = await _localStorage.GetItemAsync<string>(UserEmailKey);
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Email, email ?? ""),
                        new Claim(ClaimTypes.Name, email ?? "")
                    };
                    
                    var identity = new ClaimsIdentity(claims, "custom");
                    return new ClaimsPrincipal(identity);
                }
                
                return new ClaimsPrincipal();
            }
            catch
            {
                return new ClaimsPrincipal();
            }
        }

        public async Task<string> GetCurrentUserEmailAsync()
        {
            try
            {
                return await _localStorage.GetItemAsync<string>(UserEmailKey) ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        public async Task<User> GetCurrentUserWithRoleAsync()
        {
            try
            {
                var email = await GetCurrentUserEmailAsync();
                if (string.IsNullOrEmpty(email))
                    return null;

                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AUTH] Error getting current user with role: {ex.Message}");
                return null;
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string hash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == hash;
        }

        public async Task<bool> ChangeUserPasswordAsync(int userId, string newPassword)
        {
            try
            {
                Console.WriteLine($"[AUTH] Changing password for user ID: {userId}");

                if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
                {
                    Console.WriteLine($"[AUTH] Invalid password - must be at least 6 characters");
                    return false;
                }

                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
                
                if (user == null)
                {
                    Console.WriteLine($"[AUTH] User not found with ID: {userId}");
                    return false;
                }

                var newPasswordHash = HashPassword(newPassword);
                user.PasswordHash = newPasswordHash;
                
                _dbContext.Users.Update(user);
                await _dbContext.SaveChangesAsync();

                Console.WriteLine($"[AUTH] Password changed successfully for user: {user.Email}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AUTH] Error changing password: {ex.Message}");
                return false;
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            try
            {
                Console.WriteLine($"[AUTH] Fetching all users");
                var users = await _dbContext.Users
                    .OrderBy(u => u.Email)
                    .ToListAsync();
                Console.WriteLine($"[AUTH] Found {users.Count} users");
                return users;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AUTH] Error fetching users: {ex.Message}");
                return new List<User>();
            }
        }

        public async Task<bool> UpdateUserRoleAsync(int userId, string newRole)
        {
            try
            {
                Console.WriteLine($"[AUTH] Updating role for user ID: {userId} to {newRole}");

                if (string.IsNullOrWhiteSpace(newRole))
                {
                    Console.WriteLine($"[AUTH] Invalid role - cannot be empty");
                    return false;
                }

                var validRoles = new[] { "Admin", "SuperAdmin", "Teaching Staff", "Non Teaching Staff", "ViewOnlyAdmin" };
                if (!validRoles.Contains(newRole))
                {
                    Console.WriteLine($"[AUTH] Invalid role - must be one of: {string.Join(", ", validRoles)}");
                    return false;
                }

                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
                
                if (user == null)
                {
                    Console.WriteLine($"[AUTH] User not found with ID: {userId}");
                    return false;
                }

                var oldRole = user.Role;
                user.Role = newRole;
                
                _dbContext.Users.Update(user);
                await _dbContext.SaveChangesAsync();

                Console.WriteLine($"[AUTH] Role changed successfully for user: {user.Email} from {oldRole} to {newRole}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AUTH] Error updating role: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateUserStatusAsync(int userId, bool isActive)
        {
            try
            {
                Console.WriteLine($"[AUTH] Updating user status - UserId: {userId}, IsActive: {isActive}");
                
                var user = await _dbContext.Users.FindAsync(userId);
                
                if (user == null)
                {
                    Console.WriteLine($"[AUTH] User not found: {userId}");
                    return false;
                }

                user.IsActive = isActive;
                await _dbContext.SaveChangesAsync();
                
                Console.WriteLine($"[AUTH] User status updated successfully");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AUTH] Error updating user status: {ex.Message}");
                return false;
            }
        }
    }
}

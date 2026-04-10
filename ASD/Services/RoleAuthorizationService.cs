using ASD.Models;
using System.Threading.Tasks;

namespace ASD.Services
{
    public interface IRoleAuthorizationService
    {
        Task<bool> CanCreateAsync();
        Task<bool> CanEditAsync();
        Task<bool> CanDeleteAsync();
        Task<bool> IsAdminAsync();
        Task<bool> IsSuperAdminAsync();
        Task<bool> IsViewOnlyAdminAsync();
        Task<bool> CanViewAsync();
        Task<string> GetCurrentUserRoleAsync();
    }

    public class RoleAuthorizationService : IRoleAuthorizationService
    {
        private readonly IAuthenticationService _authenticationService;

        public RoleAuthorizationService(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        public async Task<bool> CanCreateAsync()
        {
            var role = await GetCurrentUserRoleAsync();
            // ViewOnlyAdmin cannot create
            return role == "SuperAdmin" || role == "Admin";
        }

        public async Task<bool> CanEditAsync()
        {
            var role = await GetCurrentUserRoleAsync();
            // ViewOnlyAdmin cannot edit
            return role == "SuperAdmin" || role == "Admin";
        }

        public async Task<bool> CanDeleteAsync()
        {
            var role = await GetCurrentUserRoleAsync();
            // ViewOnlyAdmin cannot delete
            return role == "SuperAdmin" || role == "Admin";
        }

        public async Task<bool> IsAdminAsync()
        {
            var role = await GetCurrentUserRoleAsync();
            return role == "Admin";
        }

        public async Task<bool> IsSuperAdminAsync()
        {
            var role = await GetCurrentUserRoleAsync();
            return role == "SuperAdmin";
        }

        public async Task<bool> IsViewOnlyAdminAsync()
        {
            var role = await GetCurrentUserRoleAsync();
            return role == "ViewOnlyAdmin";
        }

        public async Task<bool> CanViewAsync()
        {
            var role = await GetCurrentUserRoleAsync();
            // All admin roles can view
            return role == "SuperAdmin" || role == "Admin" || role == "ViewOnlyAdmin";
        }

        public async Task<string> GetCurrentUserRoleAsync()
        {
            var user = await _authenticationService.GetCurrentUserWithRoleAsync();
            return user?.Role ?? "Admin";
        }
    }
}

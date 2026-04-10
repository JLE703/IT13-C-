using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace ASD.Services
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly IAuthenticationService _authenticationService;

        public CustomAuthenticationStateProvider(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var isAuthenticated = await _authenticationService.IsAuthenticatedAsync();
                Console.WriteLine($"[AUTH_STATE_PROVIDER] GetAuthenticationStateAsync - isAuthenticated: {isAuthenticated}");
                
                if (isAuthenticated)
                {
                    var user = await _authenticationService.GetCurrentUserAsync();
                    Console.WriteLine($"[AUTH_STATE_PROVIDER] User authenticated: {user?.Identity?.Name}");
                    return new AuthenticationState(user ?? new ClaimsPrincipal());
                }
                
                Console.WriteLine($"[AUTH_STATE_PROVIDER] User not authenticated - returning empty ClaimsPrincipal");
                return new AuthenticationState(new ClaimsPrincipal());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AUTH_STATE_PROVIDER] Error: {ex.Message}");
                return new AuthenticationState(new ClaimsPrincipal());
            }
        }

        public async Task MarkUserAsAuthenticated(string email)
        {
            var user = await _authenticationService.GetCurrentUserAsync();
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
            await Task.CompletedTask;
        }

        public Task MarkUserAsLoggedOut()
        {
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(new ClaimsPrincipal())));
            return Task.CompletedTask;
        }
    }
}

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;
using ASD.Data;
using ASD.Services;

namespace ASD
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

            // Add Blazored LocalStorage
            builder.Services.AddBlazoredLocalStorage();

            // Add Authentication
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            builder.Services.AddScoped<CustomAuthenticationStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CustomAuthenticationStateProvider>());
            builder.Services.AddAuthorizationCore();

            // Load configuration from appsettings.json
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            
            var connectionString = config.GetConnectionString("DefaultConnection");
            Console.WriteLine($"[MauiProgram] Using connection string: {connectionString}");
            
            // Add DbContextFactory for services with retry logic
            builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                }));
            
            // Also add DbContext for direct injection in components
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                }));
            
            // Register Services
            builder.Services.AddScoped<EmployeeService>();
            builder.Services.AddScoped<AttendanceService>();
            builder.Services.AddScoped<AttendanceDirectService>();
            builder.Services.AddScoped<AttendanceSimpleService>();
            builder.Services.AddScoped<LeaveRequestService>();
            builder.Services.AddScoped<ChartDataService>();
            builder.Services.AddScoped<DepartmentService>();
            builder.Services.AddScoped<PayrollService>();
            builder.Services.AddScoped<BudgetService>();
            builder.Services.AddScoped<TransactionService>();
            builder.Services.AddScoped<DeductionService>();
            builder.Services.AddScoped<CashierService>();
            builder.Services.AddScoped<CashierTransactionService>();
            builder.Services.AddScoped<CashierReconciliationService>();
            builder.Services.AddScoped<SyncService>();
            builder.Services.AddScoped<IRoleAuthorizationService, RoleAuthorizationService>();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}

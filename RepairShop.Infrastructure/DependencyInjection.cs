using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RepairShop.Application.Common.Interfaces;
using RepairShop.Application.Services.Interfaces;
using RepairShop.Infrastructure.Backup;
using RepairShop.Infrastructure.Persistence;
using RepairShop.Infrastructure.Persistence.Seed;
using RepairShop.Infrastructure.Security;
using RepairShop.Infrastructure.Services;
namespace RepairShop.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ═══════════════ DbContext ═══════════════
        var connectionString =
            configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is missing or empty.");
        }
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                sql.EnableRetryOnFailure(3);
            }));
        // رجیستر IAppDbContext → AppDbContext
        services.AddScoped<IAppDbContext>(
            sp => sp.GetRequiredService<AppDbContext>());
        // ═══════════════ Services ═══════════════
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IBackupService, BackupService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IRepairService, RepairService>();
        services.AddScoped<IReportService, ReportService>();
        // ═══════════════ Seeder ═══════════════
        services.AddScoped<DbSeeder>();
        return services;
    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RepairShop.Application.Common.Interfaces;
using RepairShop.Domain.Entities;

namespace RepairShop.Infrastructure.Persistence.Seed;

public class DbSeeder
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher _hasher;
    private readonly ILogger<DbSeeder> _logger;

    public DbSeeder(
        AppDbContext context,
        IPasswordHasher hasher,
        ILogger<DbSeeder> logger)
    {
        _context = context;
        _hasher = hasher;
        _logger = logger;
    }

    public async Task SeedAsync(
        string username,
        string password,
        string fullName,
        CancellationToken ct = default)
    {
        // آیا ادمینی وجود دارد؟
        var adminExists = await _context.Admins.AnyAsync(ct);

        if (adminExists)
        {
            _logger.LogInformation("Admin already exists. Skipping seed.");
            return;
        }

        var admin = new Admin
        {
            Username = username,
            PasswordHash = _hasher.Hash(password),
            FullName = fullName
        };

        _context.Admins.Add(admin);
        await _context.SaveChangesAsync(ct);

        _logger.LogWarning(
            "Default admin created: Username={Username}. CHANGE THE PASSWORD IMMEDIATELY!",
            username);
    }
}
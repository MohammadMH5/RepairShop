using Microsoft.EntityFrameworkCore;
using RepairShop.Application.Common.Interfaces;
using RepairShop.Application.DTOs.Auth;
using RepairShop.Application.Services.Interfaces;

namespace RepairShop.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _hasher;

    public AuthService(IAppDbContext db, IPasswordHasher hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<bool> ValidateCredentialsAsync(
        LoginDto dto,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) ||
            string.IsNullOrWhiteSpace(dto.Password))
            return false;

        var admin = await _db.Admins
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Username == dto.Username, ct);

        if (admin is null)
            return false;

        return _hasher.Verify(dto.Password, admin.PasswordHash);
    }

    public async Task<(int Id, string Username, string FullName)?> GetAdminInfoAsync(
        string username,
        CancellationToken ct = default)
    {
        var admin = await _db.Admins
            .AsNoTracking()
            .Where(a => a.Username == username)
            .Select(a => new { a.Id, a.Username, a.FullName })
            .FirstOrDefaultAsync(ct);

        if (admin is null)
            return null;

        return (admin.Id, admin.Username, admin.FullName);
    }

    public async Task UpdateLastLoginAsync(
        string username,
        CancellationToken ct = default)
    {
        var admin = await _db.Admins
            .FirstOrDefaultAsync(a => a.Username == username, ct);

        if (admin is not null)
        {
            admin.LastLoginAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task<bool> ChangePasswordAsync(
        string username,
        string currentPassword,
        string newPassword,
        CancellationToken ct = default)
    {
        var admin = await _db.Admins
            .FirstOrDefaultAsync(a => a.Username == username, ct);

        if (admin is null)
            return false;

        // بررسی پسورد فعلی
        if (!_hasher.Verify(currentPassword, admin.PasswordHash))
            return false;

        // هش کردن پسورد جدید
        admin.PasswordHash = _hasher.Hash(newPassword);

        await _db.SaveChangesAsync(ct);
        return true;
    }
}
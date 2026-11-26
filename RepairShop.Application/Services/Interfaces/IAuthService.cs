using RepairShop.Application.DTOs.Auth;

namespace RepairShop.Application.Services.Interfaces;

public interface IAuthService
{
    /// <summary>
    /// اعتبارسنجی نام کاربری و رمز عبور. اگر موفق بود true برمی‌گرداند.
    /// </summary>
    Task<bool> ValidateCredentialsAsync(LoginDto dto, CancellationToken ct = default);

    /// <summary>
    /// اطلاعات ادمین را بر اساس نام کاربری برمی‌گرداند (برای ساخت Claims در لاگین).
    /// </summary>
    Task<(int Id, string Username, string FullName)?> GetAdminInfoAsync(
        string username, CancellationToken ct = default);

    /// <summary>
    /// زمان آخرین ورود را به‌روزرسانی می‌کند.
    /// </summary>
    Task UpdateLastLoginAsync(string username, CancellationToken ct = default);

    /// <summary>
    /// تغییر رمز عبور ادمین.
    /// </summary>
    Task<bool> ChangePasswordAsync(
        string username,
        string currentPassword,
        string newPassword,
        CancellationToken ct = default);
}
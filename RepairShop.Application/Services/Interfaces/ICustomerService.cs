using RepairShop.Application.Common.Models;
using RepairShop.Application.DTOs.Customers;

namespace RepairShop.Application.Services.Interfaces;

public interface ICustomerService
{
    /// <summary>
    /// جست‌وجوی صفحه‌بندی‌شده مشتریان بر اساس نام یا شماره تماس.
    /// </summary>
    Task<PagedResult<CustomerListItemDto>> SearchAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// دریافت اطلاعات کامل یک مشتری به همراه تعداد تعمیرات.
    /// </summary>
    Task<CustomerDto?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// ایجاد مشتری جدید. شناسه مشتری جدید را برمی‌گرداند.
    /// </summary>
    Task<int> CreateAsync(CreateCustomerDto dto, CancellationToken ct = default);

    /// <summary>
    /// ویرایش اطلاعات مشتری.
    /// </summary>
    Task UpdateAsync(UpdateCustomerDto dto, CancellationToken ct = default);

    /// <summary>
    /// حذف مشتری. اگر مشتری تعمیر داشته باشد، خطا می‌دهد.
    /// </summary>
    Task DeleteAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// بررسی می‌کند آیا شماره تماس قبلاً ثبت شده یا نه.
    /// </summary>
    Task<bool> PhoneExistsAsync(
        string phoneNumber,
        int? excludeId = null,
        CancellationToken ct = default);

    /// <summary>
    /// جست‌وجوی نام مشتریان برای پیشنهاد خودکار (حداقل ۳ کاراکتر).
    /// </summary>
    /// <summary>
    /// جست‌وجوی صفحه‌بندی‌شده با فیلترهای جدا برای نام و شماره تماس.
    /// </summary>
    Task<PagedResult<CustomerListItemDto>> SearchAdvancedAsync(
        string? name,
        string? phone,
        int page,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// پیشنهاد نام مشتریان برای autocomplete (حداقل ۳ کاراکتر).
    /// </summary>
    Task<List<string>> SuggestNamesAsync(
        string term,
        int maxResults = 8,
        CancellationToken ct = default);
}
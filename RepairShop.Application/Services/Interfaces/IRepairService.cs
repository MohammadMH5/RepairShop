using RepairShop.Application.Common.Models;
using RepairShop.Application.DTOs.Repairs;
using RepairShop.Domain.Enums;

namespace RepairShop.Application.Services.Interfaces;

public interface IRepairService
{
    /// <summary>
    /// جست‌وجوی صفحه‌بندی‌شده تعمیرات با فیلتر جست‌وجو و وضعیت.
    /// </summary>
    Task<PagedResult<RepairListItemDto>> SearchAsync(
        string? search,
        RepairStatus? status,
        int page,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// دریافت اطلاعات کامل یک تعمیر (شامل لیست قطعات و اطلاعات مشتری).
    /// </summary>
    Task<RepairDto?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// ثبت تعمیر جدید. شناسه تعمیر جدید را برمی‌گرداند.
    /// </summary>
    Task<int> CreateAsync(CreateRepairDto dto, CancellationToken ct = default);

    /// <summary>
    /// ویرایش تعمیر (به همراه جایگزینی قطعات).
    /// </summary>
    Task UpdateAsync(UpdateRepairDto dto, CancellationToken ct = default);

    /// <summary>
    /// حذف تعمیر (به همراه قطعات وابسته).
    /// </summary>
    Task DeleteAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// تغییر وضعیت تعمیر (مثلاً از Received به InProgress).
    /// </summary>
    Task ChangeStatusAsync(int id, RepairStatus status, CancellationToken ct = default);
}
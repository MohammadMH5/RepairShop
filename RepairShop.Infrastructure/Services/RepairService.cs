using Microsoft.EntityFrameworkCore;
using RepairShop.Application.Common.Interfaces;
using RepairShop.Application.Common.Models;
using RepairShop.Application.DTOs.Repairs;
using RepairShop.Application.Services.Interfaces;
using RepairShop.Domain.Entities;
using RepairShop.Domain.Enums;

namespace RepairShop.Infrastructure.Services;

public class RepairService : IRepairService
{
    private readonly IAppDbContext _db;

    public RepairService(IAppDbContext db)
    {
        _db = db;
    }

    // ═══════════════════════════════════════════
    //  جست‌وجو + صفحه‌بندی
    // ═══════════════════════════════════════════
    public async Task<PagedResult<RepairListItemDto>> SearchAsync(
        string? search,
        RepairStatus? status,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.Repairs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(r =>
                r.Customer.FullName.Contains(term) ||
                r.Customer.PhoneNumber.Contains(term) ||
                r.DeviceType.Contains(term) ||
                r.Brand.Contains(term));
        }

        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(r => r.ReceivedDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new RepairListItemDto
            {
                Id = r.Id,
                CustomerName = r.Customer.FullName,
                CustomerPhone = r.Customer.PhoneNumber,
                DeviceType = r.DeviceType,
                Brand = r.Brand,
                Status = r.Status,
                ReceivedDate = r.ReceivedDate,
                TotalCost = r.TotalCost
            })
            .ToListAsync(ct);

        return new PagedResult<RepairListItemDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    // ═══════════════════════════════════════════
    //  دریافت یک تعمیر کامل (با قطعات)
    // ═══════════════════════════════════════════
    public async Task<RepairDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var repair = await _db.Repairs
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => new RepairDto
            {
                Id = r.Id,
                CustomerId = r.CustomerId,
                CustomerName = r.Customer.FullName,
                CustomerPhone = r.Customer.PhoneNumber,
                DeviceType = r.DeviceType,
                Brand = r.Brand,
                Model = r.Model,
                ProblemDescription = r.ProblemDescription,
                Status = r.Status,
                ReceivedDate = r.ReceivedDate,
                DeliveredDate = r.DeliveredDate,
                PartsCost = r.PartsCost,
                LaborCost = r.LaborCost,
                TotalCost = r.TotalCost,
                Notes = r.Notes,
                Parts = r.RepairParts
                    .OrderBy(p => p.Id)
                    .Select(p => new RepairPartDto
                    {
                        Id = p.Id,
                        PartName = p.PartName,
                        Quantity = p.Quantity,
                        UnitPrice = p.UnitPrice
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);

        return repair;
    }

    // ═══════════════════════════════════════════
    //  ثبت تعمیر جدید
    // ═══════════════════════════════════════════
    public async Task<int> CreateAsync(
        CreateRepairDto dto,
        CancellationToken ct = default)
    {
        // چک وجود مشتری
        var customerExists = await _db.Customers
            .AnyAsync(c => c.Id == dto.CustomerId, ct);

        if (!customerExists)
            throw new InvalidOperationException("مشتری انتخاب‌شده یافت نشد.");

        var repair = new Repair
        {
            CustomerId = dto.CustomerId,
            DeviceType = dto.DeviceType.Trim(),
            Brand = dto.Brand.Trim(),
            Model = dto.Model?.Trim(),
            ProblemDescription = dto.ProblemDescription.Trim(),
            Status = dto.Status,
            ReceivedDate = DateTime.UtcNow,
            Notes = dto.Notes?.Trim()
        };

        // افزودن قطعات
        foreach (var partDto in dto.Parts ?? new List<RepairPartDto>())
        {
            if (string.IsNullOrWhiteSpace(partDto.PartName))
                continue;   // ردیف خالی رو نادیده بگیر

            repair.RepairParts.Add(new RepairPart
            {
                PartName = partDto.PartName.Trim(),
                Quantity = partDto.Quantity,
                UnitPrice = partDto.UnitPrice
            });
        }

        // محاسبه هزینه‌ها
        repair.PartsCost = repair.RepairParts.Sum(p => p.Quantity * p.UnitPrice);
        repair.LaborCost = dto.LaborCost;
        repair.TotalCost = repair.PartsCost + repair.LaborCost;

        // اگه مستقیم با وضعیت Delivered ثبت شد
        if (dto.Status == RepairStatus.Delivered)
            repair.DeliveredDate = DateTime.UtcNow;

        _db.Repairs.Add(repair);
        await _db.SaveChangesAsync(ct);

        return repair.Id;
    }

    // ═══════════════════════════════════════════
    //  ویرایش تعمیر (با جایگزینی قطعات)
    // ═══════════════════════════════════════════
    public async Task UpdateAsync(
        UpdateRepairDto dto,
        CancellationToken ct = default)
    {
        var repair = await _db.Repairs
            .Include(r => r.RepairParts)
            .FirstOrDefaultAsync(r => r.Id == dto.Id, ct)
            ?? throw new InvalidOperationException("تعمیر یافت نشد.");

        // چک وجود مشتری
        var customerExists = await _db.Customers
            .AnyAsync(c => c.Id == dto.CustomerId, ct);

        if (!customerExists)
            throw new InvalidOperationException("مشتری انتخاب‌شده یافت نشد.");

        // به‌روزرسانی اطلاعات اصلی
        repair.CustomerId = dto.CustomerId;
        repair.DeviceType = dto.DeviceType.Trim();
        repair.Brand = dto.Brand.Trim();
        repair.Model = dto.Model?.Trim();
        repair.ProblemDescription = dto.ProblemDescription.Trim();
        repair.LaborCost = dto.LaborCost;
        repair.Notes = dto.Notes?.Trim();

        // مدیریت تغییر وضعیت و DeliveredDate
        var oldStatus = repair.Status;
        repair.Status = dto.Status;

        if (oldStatus != RepairStatus.Delivered &&
            dto.Status == RepairStatus.Delivered)
        {
            repair.DeliveredDate = DateTime.UtcNow;
        }
        else if (oldStatus == RepairStatus.Delivered &&
                 dto.Status != RepairStatus.Delivered)
        {
            repair.DeliveredDate = null;
        }

        // جایگزینی قطعات: حذف همه قدیمی‌ها و درج جدیدها
        _db.RepairParts.RemoveRange(repair.RepairParts);
        repair.RepairParts.Clear();

        foreach (var partDto in dto.Parts ?? new List<RepairPartDto>())
        {
            if (string.IsNullOrWhiteSpace(partDto.PartName))
                continue;

            repair.RepairParts.Add(new RepairPart
            {
                RepairId = repair.Id,
                PartName = partDto.PartName.Trim(),
                Quantity = partDto.Quantity,
                UnitPrice = partDto.UnitPrice
            });
        }

        // محاسبه مجدد
        repair.PartsCost = repair.RepairParts.Sum(p => p.Quantity * p.UnitPrice);
        repair.TotalCost = repair.PartsCost + repair.LaborCost;

        await _db.SaveChangesAsync(ct);
    }

    // ═══════════════════════════════════════════
    //  حذف تعمیر
    // ═══════════════════════════════════════════
    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var repair = await _db.Repairs
            .FirstOrDefaultAsync(r => r.Id == id, ct)
            ?? throw new InvalidOperationException("تعمیر یافت نشد.");

        // قطعات به خاطر Cascade خودکار حذف می‌شن
        _db.Repairs.Remove(repair);
        await _db.SaveChangesAsync(ct);
    }

    // ═══════════════════════════════════════════
    //  تغییر وضعیت (سریع)
    // ═══════════════════════════════════════════
    public async Task ChangeStatusAsync(
        int id,
        RepairStatus status,
        CancellationToken ct = default)
    {
        var repair = await _db.Repairs
            .FirstOrDefaultAsync(r => r.Id == id, ct)
            ?? throw new InvalidOperationException("تعمیر یافت نشد.");

        var oldStatus = repair.Status;
        repair.Status = status;

        // مدیریت DeliveredDate
        if (status == RepairStatus.Delivered && oldStatus != RepairStatus.Delivered)
            repair.DeliveredDate = DateTime.UtcNow;
        else if (status != RepairStatus.Delivered && oldStatus == RepairStatus.Delivered)
            repair.DeliveredDate = null;

        await _db.SaveChangesAsync(ct);
    }
}
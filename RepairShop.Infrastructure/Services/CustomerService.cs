using Microsoft.EntityFrameworkCore;
using RepairShop.Application.Common.Interfaces;
using RepairShop.Application.Common.Models;
using RepairShop.Application.DTOs.Customers;
using RepairShop.Application.Services.Interfaces;
using RepairShop.Domain.Entities;

namespace RepairShop.Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private readonly IAppDbContext _db;

    public CustomerService(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<CustomerListItemDto>> SearchAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        // صفحه و سایز معتبر
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.Customers.AsNoTracking();

        // جست‌وجو روی نام یا شماره
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c =>
                c.FullName.Contains(term) ||
                c.PhoneNumber.Contains(term));
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerListItemDto
            {
                Id = c.Id,
                FullName = c.FullName,
                PhoneNumber = c.PhoneNumber,
                RepairsCount = c.Repairs.Count,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync(ct);

        return new PagedResult<CustomerListItemDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<CustomerDto?> GetByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        var customer = await _db.Customers
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                FullName = c.FullName,
                PhoneNumber = c.PhoneNumber,
                Address = c.Address,
                Notes = c.Notes,
                RepairsCount = c.Repairs.Count,
                CreatedAt = c.CreatedAt
            })
            .FirstOrDefaultAsync(ct);

        return customer;
    }

    public async Task<int> CreateAsync(
        CreateCustomerDto dto,
        CancellationToken ct = default)
    {
        // چک تکراری نبودن شماره
        if (await PhoneExistsAsync(dto.PhoneNumber, null, ct))
            throw new InvalidOperationException("شماره تماس قبلاً برای مشتری دیگری ثبت شده است.");

        var customer = new Customer
        {
            FullName = dto.FullName.Trim(),
            PhoneNumber = dto.PhoneNumber.Trim(),
            Address = dto.Address?.Trim(),
            Notes = dto.Notes?.Trim()
        };

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync(ct);

        return customer.Id;
    }

    public async Task UpdateAsync(
        UpdateCustomerDto dto,
        CancellationToken ct = default)
    {
        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.Id == dto.Id, ct)
            ?? throw new InvalidOperationException("مشتری یافت نشد.");

        // چک تکرار شماره (به جز خود این مشتری)
        if (await PhoneExistsAsync(dto.PhoneNumber, dto.Id, ct))
            throw new InvalidOperationException("شماره تماس قبلاً برای مشتری دیگری ثبت شده است.");

        customer.FullName = dto.FullName.Trim();
        customer.PhoneNumber = dto.PhoneNumber.Trim();
        customer.Address = dto.Address?.Trim();
        customer.Notes = dto.Notes?.Trim();

        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new InvalidOperationException("مشتری یافت نشد.");

        // چک داشتن تعمیر
        var hasRepairs = await _db.Repairs
            .AnyAsync(r => r.CustomerId == id, ct);

        if (hasRepairs)
            throw new InvalidOperationException(
                "این مشتری تعمیرات ثبت‌شده دارد و قابل حذف نیست. ابتدا تعمیرات را حذف کنید.");

        _db.Customers.Remove(customer);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> PhoneExistsAsync(
        string phoneNumber,
        int? excludeId = null,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return false;

        var normalized = phoneNumber.Trim();

        var query = _db.Customers.Where(c => c.PhoneNumber == normalized);

        if (excludeId.HasValue)
            query = query.Where(c => c.Id != excludeId.Value);

        return await query.AnyAsync(ct);
    }

    public async Task<PagedResult<CustomerListItemDto>> SearchAdvancedAsync(
    string? name,
    string? phone,
    int page,
    int pageSize,
    CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(name))
        {
            var nameTerm = name.Trim();
            query = query.Where(c => c.FullName.Contains(nameTerm));
        }

        if (!string.IsNullOrWhiteSpace(phone))
        {
            var phoneTerm = phone.Trim();
            query = query.Where(c => c.PhoneNumber.Contains(phoneTerm));
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerListItemDto
            {
                Id = c.Id,
                FullName = c.FullName,
                PhoneNumber = c.PhoneNumber,
                RepairsCount = c.Repairs.Count,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync(ct);

        return new PagedResult<CustomerListItemDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<List<string>> SuggestNamesAsync(
        string term,
        int maxResults = 8,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(term) || term.Trim().Length < 3)
            return new List<string>();

        var normalized = term.Trim();

        return await _db.Customers
            .AsNoTracking()
            .Where(c => c.FullName.Contains(normalized))
            .Select(c => c.FullName)
            .Distinct()
            .OrderBy(n => n)
            .Take(maxResults)
            .ToListAsync(ct);
    }
}
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RepairShop.Application.Common.Interfaces;
using RepairShop.Domain.Enums;

namespace RepairShop.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IAppDbContext _db;

    public IndexModel(IAppDbContext db)
    {
        _db = db;
    }

    // ─── آمار ───
    public int TotalCustomers { get; set; }
    public int TodayRepairs { get; set; }
    public int InProgressRepairs { get; set; }
    public decimal TodayRevenue { get; set; }

    // ─── تعمیرات اخیر ───
    public List<RecentRepair> RecentRepairs { get; set; } = new();

    public class RecentRepair
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string DeviceType { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public RepairStatus Status { get; set; }
        public string StatusText => Status switch
        {
            RepairStatus.Received => "دریافت شده",
            RepairStatus.InProgress => "در حال تعمیر",
            RepairStatus.Completed => "تکمیل شده",
            RepairStatus.Delivered => "تحویل شده",
            _ => "-"
        };
        public string StatusClass => Status switch
        {
            RepairStatus.Received => "badge-received",
            RepairStatus.InProgress => "badge-progress",
            RepairStatus.Completed => "badge-completed",
            RepairStatus.Delivered => "badge-delivered",
            _ => ""
        };
        public DateTime ReceivedDate { get; set; }
        public decimal TotalCost { get; set; }
    }

    public async Task OnGetAsync()
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        // آمار
        TotalCustomers = await _db.Customers.CountAsync();

        TodayRepairs = await _db.Repairs
            .CountAsync(r => r.ReceivedDate >= today && r.ReceivedDate < tomorrow);

        InProgressRepairs = await _db.Repairs
            .CountAsync(r => r.Status == RepairStatus.InProgress ||
                             r.Status == RepairStatus.Received);

        TodayRevenue = await _db.Repairs
            .Where(r => r.ReceivedDate >= today && r.ReceivedDate < tomorrow)
            .SumAsync(r => (decimal?)r.TotalCost) ?? 0;

        // ۵ تعمیر اخیر
        RecentRepairs = await _db.Repairs
            .AsNoTracking()
            .OrderByDescending(r => r.ReceivedDate)
            .Take(5)
            .Select(r => new RecentRepair
            {
                Id = r.Id,
                CustomerName = r.Customer.FullName,
                DeviceType = r.DeviceType,
                Brand = r.Brand,
                Status = r.Status,
                ReceivedDate = r.ReceivedDate,
                TotalCost = r.TotalCost
            })
            .ToListAsync();
    }
}
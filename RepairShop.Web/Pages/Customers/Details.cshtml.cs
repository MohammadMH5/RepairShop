using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepairShop.Application.Common.Interfaces;
using RepairShop.Application.DTOs.Customers;
using RepairShop.Application.Services.Interfaces;
using RepairShop.Domain.Enums;

namespace RepairShop.Web.Pages.Customers;

public class DetailsModel : PageModel
{
    private readonly ICustomerService _customerService;
    private readonly IAppDbContext _db;

    public DetailsModel(ICustomerService customerService, IAppDbContext db)
    {
        _customerService = customerService;
        _db = db;
    }

    public CustomerDto Customer { get; set; } = null!;
    public List<CustomerRepair> CustomerRepairs { get; set; } = new();

    public class CustomerRepair
    {
        public int Id { get; set; }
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

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var customer = await _customerService.GetByIdAsync(id);
        if (customer is null)
            return NotFound();

        Customer = customer;

        CustomerRepairs = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
            .ToListAsync(
                _db.Repairs
                    .Where(r => r.CustomerId == id)
                    .OrderByDescending(r => r.ReceivedDate)
                    .Select(r => new CustomerRepair
                    {
                        Id = r.Id,
                        DeviceType = r.DeviceType,
                        Brand = r.Brand,
                        Status = r.Status,
                        ReceivedDate = r.ReceivedDate,
                        TotalCost = r.TotalCost
                    }));

        return Page();
    }
}
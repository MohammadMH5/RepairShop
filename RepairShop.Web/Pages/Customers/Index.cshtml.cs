using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepairShop.Application.Common.Models;
using RepairShop.Application.DTOs.Customers;
using RepairShop.Application.Services.Interfaces;

namespace RepairShop.Web.Pages.Customers;

public class IndexModel : PageModel
{
    private readonly ICustomerService _customerService;

    public IndexModel(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public PagedResult<CustomerListItemDto> Customers { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? NameSearch { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? PhoneSearch { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    [BindProperty(SupportsGet = true)]
    public int PageSize { get; set; } = 15;

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task OnGetAsync()
    {
        Customers = await _customerService.SearchAdvancedAsync(
            NameSearch, PhoneSearch, PageNumber, PageSize);
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            await _customerService.DeleteAsync(id);
            TempData["SuccessMessage"] = "مشتری با موفقیت حذف شد.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToPage();
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepairShop.Application.Common.Models;
using RepairShop.Application.DTOs.Repairs;
using RepairShop.Application.Services.Interfaces;
using RepairShop.Domain.Enums;

namespace RepairShop.Web.Pages.Repairs;

public class IndexModel : PageModel
{
    private readonly IRepairService _repairService;

    public IndexModel(IRepairService repairService)
    {
        _repairService = repairService;
    }

    public PagedResult<RepairListItemDto> Repairs { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public RepairStatus? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    [BindProperty(SupportsGet = true)]
    public int PageSize { get; set; } = 15;

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task OnGetAsync()
    {
        Repairs = await _repairService.SearchAsync(Search, Status, PageNumber, PageSize);
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            await _repairService.DeleteAsync(id);
            TempData["SuccessMessage"] = "تعمیر با موفقیت حذف شد.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToPage();
    }
}
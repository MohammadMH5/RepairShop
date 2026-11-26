using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepairShop.Application.DTOs.Repairs;
using RepairShop.Application.Services.Interfaces;
using RepairShop.Domain.Enums;

namespace RepairShop.Web.Pages.Repairs;

public class DetailsModel : PageModel
{
    private readonly IRepairService _repairService;

    public DetailsModel(IRepairService repairService)
    {
        _repairService = repairService;
    }

    public RepairDto Repair { get; set; } = null!;

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var repair = await _repairService.GetByIdAsync(id);
        if (repair is null)
            return NotFound();

        Repair = repair;
        return Page();
    }

    public async Task<IActionResult> OnPostChangeStatusAsync(int id, RepairStatus status)
    {
        try
        {
            await _repairService.ChangeStatusAsync(id, status);
            TempData["SuccessMessage"] = "وضعیت تعمیر با موفقیت تغییر کرد.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToPage(new { id });
    }

    public string GetStatusText(RepairStatus status) => status switch
    {
        RepairStatus.Received => "دریافت شده",
        RepairStatus.InProgress => "در حال تعمیر",
        RepairStatus.Completed => "تکمیل شده",
        RepairStatus.Delivered => "تحویل شده",
        _ => "-"
    };

    public string GetStatusClass(RepairStatus status) => status switch
    {
        RepairStatus.Received => "badge-received",
        RepairStatus.InProgress => "badge-progress",
        RepairStatus.Completed => "badge-completed",
        RepairStatus.Delivered => "badge-delivered",
        _ => ""
    };
}
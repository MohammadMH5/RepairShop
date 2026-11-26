using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RepairShop.Application.DTOs.Repairs;
using RepairShop.Application.Services.Interfaces;

namespace RepairShop.Web.Pages.Repairs;

public class EditModel : PageModel
{
    private readonly IRepairService _repairService;
    private readonly ICustomerService _customerService;

    public EditModel(
        IRepairService repairService,
        ICustomerService customerService)
    {
        _repairService = repairService;
        _customerService = customerService;
    }

    [BindProperty]
    public UpdateRepairDto Input { get; set; } = new();

    public List<SelectListItem> CustomerOptions { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var repair = await _repairService.GetByIdAsync(id);
        if (repair is null)
            return NotFound();

        Input = new UpdateRepairDto
        {
            Id = repair.Id,
            CustomerId = repair.CustomerId,
            DeviceType = repair.DeviceType,
            Brand = repair.Brand,
            Model = repair.Model,
            ProblemDescription = repair.ProblemDescription,
            Status = repair.Status,
            LaborCost = repair.LaborCost,
            Notes = repair.Notes,
            Parts = repair.Parts.Select(p => new RepairPartDto
            {
                Id = p.Id,
                PartName = p.PartName,
                Quantity = p.Quantity,
                UnitPrice = p.UnitPrice
            }).ToList()
        };

        await LoadCustomersAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadCustomersAsync();
            return Page();
        }

        try
        {
            await _repairService.UpdateAsync(Input);
            TempData["SuccessMessage"] = "تعمیر با موفقیت ویرایش شد.";
            return RedirectToPage("Details", new { id = Input.Id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadCustomersAsync();
            return Page();
        }
    }

    private async Task LoadCustomersAsync()
    {
        var customers = await _customerService.SearchAsync(null, 1, 1000);
        CustomerOptions = customers.Items
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = $"{c.FullName} - {c.PhoneNumber}"
            })
            .ToList();
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RepairShop.Application.DTOs.Repairs;
using RepairShop.Application.Services.Interfaces;
using RepairShop.Domain.Enums;

namespace RepairShop.Web.Pages.Repairs;

public class CreateModel : PageModel
{
    private readonly IRepairService _repairService;
    private readonly ICustomerService _customerService;

    public CreateModel(
        IRepairService repairService,
        ICustomerService customerService)
    {
        _repairService = repairService;
        _customerService = customerService;
    }

    [BindProperty]
    public CreateRepairDto Input { get; set; } = new();

    public List<SelectListItem> CustomerOptions { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? customerId)
    {
        await LoadCustomersAsync();

        if (customerId.HasValue)
            Input.CustomerId = customerId.Value;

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
            var id = await _repairService.CreateAsync(Input);
            TempData["SuccessMessage"] = $"تعمیر #{id} با موفقیت ثبت شد.";
            return RedirectToPage("Details", new { id });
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
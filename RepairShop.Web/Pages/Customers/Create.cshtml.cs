using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepairShop.Application.DTOs.Customers;
using RepairShop.Application.Services.Interfaces;

namespace RepairShop.Web.Pages.Customers;

public class CreateModel : PageModel
{
    private readonly ICustomerService _customerService;

    public CreateModel(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [BindProperty]
    public CreateCustomerDto Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        try
        {
            await _customerService.CreateAsync(Input);
            TempData["SuccessMessage"] = "مشتری با موفقیت ثبت شد.";
            return RedirectToPage("Index");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepairShop.Application.Services.Interfaces;

namespace RepairShop.Web.Pages.Customers;

public class SuggestModel : PageModel
{
    private readonly ICustomerService _customerService;

    public SuggestModel(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<IActionResult> OnGetAsync(string term)
    {
        var suggestions = await _customerService.SuggestNamesAsync(term);
        return new JsonResult(suggestions);
    }
}
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepairShop.Application.Services.Interfaces;

namespace RepairShop.Web.Pages;

public class ChangePasswordModel : PageModel
{
    private readonly IAuthService _authService;

    public ChangePasswordModel(IAuthService authService)
    {
        _authService = authService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "رمز عبور فعلی الزامی است")]
        [DataType(DataType.Password)]
        [Display(Name = "رمز عبور فعلی")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز عبور جدید الزامی است")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "رمز عبور باید حداقل ۸ کاراکتر باشد")]
        [DataType(DataType.Password)]
        [Display(Name = "رمز عبور جدید")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "تکرار رمز عبور الزامی است")]
        [DataType(DataType.Password)]
        [Display(Name = "تکرار رمز عبور جدید")]
        [Compare(nameof(NewPassword), ErrorMessage = "تکرار رمز عبور مطابقت ندارد")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        // چک: پسورد جدید نباید همون قبلی باشه
        if (Input.NewPassword == Input.CurrentPassword)
        {
            ModelState.AddModelError(string.Empty,
                "رمز عبور جدید باید با رمز فعلی متفاوت باشد.");
            return Page();
        }

        // چک: پسورد جدید باید حداقل یک حرف و یک عدد داشته باشه
        if (!Input.NewPassword.Any(char.IsLetter) ||
            !Input.NewPassword.Any(char.IsDigit))
        {
            ModelState.AddModelError(string.Empty,
                "رمز عبور جدید باید ترکیبی از حرف و عدد باشد.");
            return Page();
        }

        var username = User.Identity?.Name;
        if (string.IsNullOrEmpty(username))
        {
            ModelState.AddModelError(string.Empty, "خطا در شناسایی کاربر.");
            return Page();
        }

        var result = await _authService.ChangePasswordAsync(
            username,
            Input.CurrentPassword,
            Input.NewPassword);

        if (!result)
        {
            ModelState.AddModelError(string.Empty,
                "رمز عبور فعلی اشتباه است.");
            return Page();
        }

        TempData["SuccessMessage"] = "رمز عبور با موفقیت تغییر کرد.";
        return RedirectToPage("/Index");
    }
}
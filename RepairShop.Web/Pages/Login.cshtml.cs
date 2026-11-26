using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using RepairShop.Application.DTOs.Auth;
using RepairShop.Application.Services.Interfaces;

namespace RepairShop.Web.Pages;

[EnableRateLimiting("login")]
public class LoginModel : PageModel
{
    private readonly IAuthService _authService;

    public LoginModel(IAuthService authService)
    {
        _authService = authService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    [BindProperty]
    public bool RememberMe { get; set; }

    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "نام کاربری الزامی است")]
        [Display(Name = "نام کاربری")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز عبور الزامی است")]
        [DataType(DataType.Password)]
        [Display(Name = "رمز عبور")]
        public string Password { get; set; } = string.Empty;
    }

    public IActionResult OnGet()
    {
        // اگه قبلاً لاگین کرده، بفرست داشبورد
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToPage("/Index");

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return Page();

        var dto = new LoginDto
        {
            Username = Input.Username.Trim(),
            Password = Input.Password
        };

        var isValid = await _authService.ValidateCredentialsAsync(dto);

        if (!isValid)
        {
            // پیام عمومی — نه «کاربر نیست» نه «پسورد غلط» (جلوگیری از افشای اطلاعات)
            ErrorMessage = "نام کاربری یا رمز عبور اشتباه است.";
            return Page();
        }

        // گرفتن اطلاعات ادمین برای Claims
        var adminInfo = await _authService.GetAdminInfoAsync(dto.Username);
        if (adminInfo is null)
        {
            ErrorMessage = "خطا در دریافت اطلاعات کاربر.";
            return Page();
        }

        // ساخت Claims
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, adminInfo.Value.Id.ToString()),
            new(ClaimTypes.Name, adminInfo.Value.Username),
            new("FullName", adminInfo.Value.FullName),
            new(ClaimTypes.Role, "Admin")
        };

        var identity = new ClaimsIdentity(
            claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = RememberMe,
            ExpiresUtc = RememberMe
                ? DateTimeOffset.UtcNow.AddDays(30)
                : DateTimeOffset.UtcNow.AddHours(8)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            authProperties);

        // ثبت زمان آخرین ورود
        await _authService.UpdateLastLoginAsync(dto.Username);

        // بازگشت به صفحه قبلی یا داشبورد
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToPage("/Index");
    }
}
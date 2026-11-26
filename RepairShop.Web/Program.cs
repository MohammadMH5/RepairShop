using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using RepairShop.Infrastructure;
using RepairShop.Infrastructure.Persistence;
using RepairShop.Infrastructure.Persistence.Seed;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// ═══════════════ Services ═══════════════
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Login");
});

// ─── Cookie Authentication (امن) ───
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.LogoutPath = "/Logout";
        options.AccessDeniedPath = "/Login";

        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        options.Cookie.HttpOnly = true;                     // JS نتونه بخونه
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;  // فقط HTTPS
        options.Cookie.SameSite = SameSiteMode.Strict;      // ضد CSRF
        options.Cookie.Name = "RepairShop.Auth";
    });

builder.Services.AddAuthorization();

// ─── Rate Limiting (ضد Brute Force) ───
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;

    // برای Login: حداکثر ۵ تلاش در ۵ دقیقه
    options.AddFixedWindowLimiter("login", opts =>
    {
        opts.PermitLimit = 5;
        opts.Window = TimeSpan.FromMinutes(5);
        opts.QueueLimit = 0;
    });

    // برای بقیه: حداکثر ۶۰ درخواست در دقیقه
    options.AddFixedWindowLimiter("general", opts =>
    {
        opts.PermitLimit = 60;
        opts.Window = TimeSpan.FromMinutes(1);
        opts.QueueLimit = 10;
    });
});

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// ═══════════════ Middleware Pipeline ═══════════════
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();              // HTTP Strict Transport Security
}

app.UseHttpsRedirection();      // Redirect HTTP → HTTPS
app.UseStaticFiles();
app.UseRouting();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

// ═══════════════ Auto-Migrate + Seed ═══════════════
using (var scope = app.Services.CreateScope())
{
    var config = scope.ServiceProvider
        .GetRequiredService<IConfiguration>();
    var adminSection = config.GetSection("AdminSeed");
    var username = adminSection["Username"];
    var password = adminSection["Password"];
    var fullName = adminSection["FullName"];
    if (string.IsNullOrWhiteSpace(username) ||
        string.IsNullOrWhiteSpace(password) ||
        string.IsNullOrWhiteSpace(fullName))
    {
        throw new InvalidOperationException(
            "AdminSeed configuration is missing.");
    }
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    var seeder = scope.ServiceProvider
        .GetRequiredService<DbSeeder>();
    await seeder.SeedAsync(
        username: username,
        password: password,
        fullName: fullName);
}


app.Run();
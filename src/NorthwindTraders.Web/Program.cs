using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindTraders.Web.Data;
using NorthwindTraders.Web.Workflows.ProductRestock.Services;
using NorthwindTraders.Web.Workflows.Checkout.Services;
using NorthwindTraders.Web.Workflows.ReturnRefund.Services;
using NorthwindTraders.Web.Workflows.ReceiveShipment.Services;
using NorthwindTraders.Web.Workflows.AmendOrder.Services;
using NorthwindTraders.Web.Workflows.PayOrder.Services;
using NorthwindTraders.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------
// Blazor Server
// -----------------------------------------------------------------
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// -----------------------------------------------------------------
// Authentication + Authorization (Lab 2 retention scaffold — rubric D1)
// A minimal, self-contained cookie scheme so the transactional workflows
// can require sign-in with zero external setup. Keep this sign-in as it is:
// do not remove it or swap in other wiring. Your workflow pages add
// @attribute [Authorize] on top of it (rubric D1).
// -----------------------------------------------------------------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/login";
    });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// -----------------------------------------------------------------
// Database: EF Core + SQLite
// SQLite for portability -- no Docker or SQL Server setup needed.
// The database file is created automatically on first run.
// -----------------------------------------------------------------
builder.Services.AddDbContext<NorthwindContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("NorthwindDb")));

// -----------------------------------------------------------------
// Application Services (scoped -- one per request, matches EF Core lifetime)
// -----------------------------------------------------------------
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IResetDataService, ResetDataService>();

// -----------------------------------------------------------------
// Workflow Services (scoped -- one per request, matches EF Core lifetime)
// -----------------------------------------------------------------
builder.Services.AddScoped<IRestockService, RestockService>();
builder.Services.AddScoped<ICheckoutService, CheckoutService>();
builder.Services.AddScoped<IReturnRefundService, ReturnRefundService>();
builder.Services.AddScoped<IReceiveShipmentService, ReceiveShipmentService>();
builder.Services.AddScoped<IAmendOrderService, AmendOrderService>();
builder.Services.AddScoped<IPayOrderService, PayOrderService>();

var app = builder.Build();

// -----------------------------------------------------------------
// Ensure database is created with seed data on startup
// -----------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<NorthwindContext>();
    context.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapRazorComponents<NorthwindTraders.Web.Components.App>()
    .AddInteractiveServerRenderMode();

// -----------------------------------------------------------------
// Minimal sign-in / sign-out endpoints for the cookie scheme above.
// Demo authentication: any non-empty username signs in. A real app
// validates credentials against an IdP.
// -----------------------------------------------------------------
app.MapPost("/auth/login", async (HttpContext http,
    [FromForm] string username, [FromForm] string? returnUrl) =>
{
    if (string.IsNullOrWhiteSpace(username))
        return Results.LocalRedirect("/login");

    var claims = new[] { new Claim(ClaimTypes.Name, username) };
    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(identity));

    var target = string.IsNullOrWhiteSpace(returnUrl) ? "/" : "/" + returnUrl!.TrimStart('/');
    return Results.LocalRedirect(target);
}).DisableAntiforgery();

app.MapPost("/auth/logout", async (HttpContext http) =>
{
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.LocalRedirect("/");
}).DisableAntiforgery();

app.Run();

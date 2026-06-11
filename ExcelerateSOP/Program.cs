using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
using ExcelerateSOP.Services;

var builder = WebApplication.CreateBuilder(args);

// Persist Data Protection keys so OIDC state/nonce cookies survive restarts.
// Without this, restarting the app mid-login produces "message.State is null".
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(
        new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "DataProtection-Keys")))
    .SetApplicationName("ChipCentral");

// Cookie policy — MUST be registered before AddAuthentication.
// SameSiteMode.Unspecified lets the OIDC handler control the SameSite value on
// its own correlation/nonce cookies so they survive the cross-site Azure AD redirect.
builder.Services.AddCookiePolicy(options =>
{
    options.MinimumSameSitePolicy = SameSiteMode.Unspecified;
    options.Secure = CookieSecurePolicy.SameAsRequest;
});

// Configure Microsoft.Identity.Web for Azure AD authentication
builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"));

// When the auth cookie expires, ASP.NET Core normally issues a 302 redirect to
// the Azure AD login page for ALL requests — including browser fetch() calls.
// A fetch() follows the redirect cross-origin ? CORS blocks it ? ERR_FAILED.
// Fix: intercept the redirect event and return 401 JSON for any /api/* request
// so the chat widget can handle it gracefully instead of crashing.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode  = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            return context.Response.WriteAsync(
                "{\"error\":\"Session expired. Please refresh the page and sign in again.\"}");
        }

        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode  = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            return context.Response.WriteAsync(
                "{\"error\":\"Access denied.\"}");
        }

        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});

builder.Services.AddControllersWithViews()
    .AddMicrosoftIdentityUI();

builder.Services.AddRazorPages();

// SharePoint integration layer
builder.Services.AddScoped<SharePointService>();

// Copilot Studio bot integration
builder.Services.AddHttpClient("CopilotBot");
builder.Services.AddScoped<CopilotBotService>();

// Session (used by TasksController toggle)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name        = ".ChipCentral.Session";
    options.IdleTimeout        = TimeSpan.FromHours(4);
    options.Cookie.HttpOnly    = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite    = SameSiteMode.Lax;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// CookiePolicy MUST come before UseAuthentication so the OIDC correlation
// cookie is written with the correct SameSite setting before the redirect.
app.UseCookiePolicy();

app.UseAuthentication();
app.UseAuthorization();

// Session after auth so the user identity is resolved first.
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();


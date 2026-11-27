using Example;
using Example.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddLocalization(o => o.ResourcesPath = "Resources");
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseRequestLocalization(new RequestLocalizationOptions().SetDefaultCulture("en-US").AddSupportedCultures("en-US", "es-ES", "ar-EG").AddSupportedUICultures("en-US", "es-ES", "ar-EG"));
app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/culture/{culture}", (string culture, HttpContext context) =>
{
    if (!new[]
    {
        "en-US",
        "es-ES",
        "ar-EG"
    }.Contains(culture))
        return Results.BadRequest();
    context.Response.Cookies.Append(Microsoft.AspNetCore.Localization.CookieRequestCultureProvider.DefaultCookieName, Microsoft.AspNetCore.Localization.CookieRequestCultureProvider.MakeCookieValue(new Microsoft.AspNetCore.Localization.RequestCulture(culture)), new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Lax, Secure = context.Request.IsHttps, IsEssential = true, Expires = DateTimeOffset.UtcNow.AddYears(1) });
    return Results.LocalRedirect("/" + (context.Request.Query["route"] == "true" ? culture : ""));
});
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 224 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}

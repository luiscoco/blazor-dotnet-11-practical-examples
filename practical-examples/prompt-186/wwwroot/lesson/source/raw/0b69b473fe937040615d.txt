using Example;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Example.Components;
using Example.Components.Account;
using Example.Data;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
}).AddIdentityCookies();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
}).AddEntityFrameworkStores<ApplicationDbContext>().AddSignInManager().AddDefaultTokenProviders();
builder.Services.AddSingleton<IEmailSender<ApplicationUser>, SmtpEmailSender>();
builder.Services.AddAuthorization(o => o.AddPolicy("Workshop.Manage", p => p.RequireClaim("permission", "workshops.manage")));
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();
app.MapGet("/api/private", (System.Security.Claims.ClaimsPrincipal user) => Results.Ok(new { name = user.Identity!.Name })).RequireAuthorization();
app.MapGet("/api/admin", () => Results.Ok("Workshop admin")).RequireAuthorization("Workshop.Manage");
app.MapGet("/api/records/{owner}", (string owner, System.Security.Claims.ClaimsPrincipal user) => owner == user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ? Results.Ok(new { owner, title = "Private workshop notes" }) : Results.Forbid()).RequireAuthorization();
app.MapGet("/api/tenant-records", (System.Security.Claims.ClaimsPrincipal user) =>
{
    var tenant = user.FindFirst("tenant_id")?.Value;
    return string.IsNullOrEmpty(tenant) ? Results.Forbid() : Results.Ok(new[] { new { tenantId = tenant, title = "Tenant-scoped workshop plan" } });
}).RequireAuthorization();
app.Run();

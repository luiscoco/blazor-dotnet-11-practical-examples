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

using (var scope = app.Services.CreateScope())
{
    var manager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var email = app.Configuration["Authorization:ManagerEmail"];
    if (email is not null && await manager.FindByEmailAsync(email)is { } member && member.EmailConfirmed)
    {
        var claims = await manager.GetClaimsAsync(member);
        foreach (var claim in new[]
        {
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "WorkshopManager"),
            new System.Security.Claims.Claim("permission", "workshops.manage")
        }

        )
            if (!claims.Any(c => c.Type == claim.Type && c.Value == claim.Value))
            {
                var result = await manager.AddClaimAsync(member, claim);
                if (!result.Succeeded)
                    throw new InvalidOperationException("Could not assign configured manager claims");
            }
    }
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();
app.MapGet("/api/private", (System.Security.Claims.ClaimsPrincipal user) => Results.Ok(new { name = user.Identity!.Name })).RequireAuthorization();
app.MapGet("/api/admin", () => Results.Ok("Workshop admin")).RequireAuthorization("Workshop.Manage");
app.MapGet("/api/role-managed", () => Results.Ok("Workshop manager operation")).RequireAuthorization(p => p.RequireRole("WorkshopManager"));
app.Run();

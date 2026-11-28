using System.Security.Cryptography;
using System.Text;
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 6_000_000);
var token = builder.Configuration["Upload:Token"] ?? throw new InvalidOperationException("Configure Upload__Token before starting the upload API.");
var directory = Path.GetFullPath(builder.Configuration["Upload:Directory"] ?? Path.Combine(builder.Environment.ContentRootPath, "uploads"));
Directory.CreateDirectory(directory);
var app = builder.Build();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapPost("/upload", async (HttpRequest request) =>
{
    var actual = Encoding.UTF8.GetBytes(request.Headers.Authorization.ToString());
    var expected = Encoding.UTF8.GetBytes("Bearer " + token);
    if (!CryptographicOperations.FixedTimeEquals(actual, expected)) return Results.Unauthorized();
    var form = await request.ReadFormAsync(request.HttpContext.RequestAborted);
    var file = form.Files.GetFile("file");
    if (file is null || file.Length == 0 || file.Length > 5_000_000) return Results.BadRequest("Choose a nonempty file up to 5 MB.");
    var stored = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".bin");
    await using (var output = File.Create(stored)) await file.CopyToAsync(output, request.HttpContext.RequestAborted);
    await using var input = File.OpenRead(stored);
    var hash = Convert.ToHexStringLower(await SHA256.HashDataAsync(input, request.HttpContext.RequestAborted));
    return Results.Ok(new { filename = Path.GetFileName(file.FileName), bytes = file.Length, sha256 = hash });
});
app.Run();

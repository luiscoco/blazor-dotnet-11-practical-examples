using Microsoft.Playwright;
using Xunit;

public class BrowserTests
{
    [Fact]
    public async Task BookingWorksInBrowser()
    {
        var url = Environment.GetEnvironmentVariable("EXAMPLE_BASE_URL");
        if (string.IsNullOrEmpty(url))
            throw new InvalidOperationException("Start the app and set EXAMPLE_BASE_URL before running browser tests.");
        using var pw = await Playwright.CreateAsync();
        await using var browser = await pw.Chromium.LaunchAsync(new() { ExecutablePath = Environment.GetEnvironmentVariable("PLAYWRIGHT_CHROMIUM_EXECUTABLE") });
        var page = await browser.NewPageAsync();
        page.Console += (_, message) => Console.WriteLine($"Browser {message.Type}: {message.Text}");
        page.PageError += (_, error) => Console.WriteLine($"Browser error: {error}");
        page.RequestFailed += (_, request) => Console.WriteLine($"Failed request: {new Uri(request.Url).AbsolutePath}: {request.Failure}");
        await page.GotoAsync(url);
        await Assertions.Expect(page.GetByTestId("renderer-ready")).ToHaveTextAsync("True", new() { Timeout = 60000 });
        await page.GetByRole(AriaRole.Button, new() { Name = "Book seat" }).ClickAsync();
        await Assertions.Expect(page.GetByTestId("seats")).ToHaveTextAsync("1 / 3");
    }
}

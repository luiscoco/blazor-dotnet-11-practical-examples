using Bunit;
using Xunit;
using Course.Learning;
using Example;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.DependencyInjection;

public class LessonTests
{
    [Fact]
    public void GuideShowsMatchingImageAndRealImplementation()
    {
        using var context = new BunitContext();
        var view = context.Render<LessonGuide>();
        Assert.EndsWith("/lesson/infographic.png", view.Find("img").GetAttribute("src"));
        Assert.Contains("EnvironmentProbe.cs", view.Markup);
        Assert.Contains("ProcessStartInfo", view.Markup);
        Assert.Contains("dotnet --list-sdks", view.Markup);
    }

    [Fact]
    public async Task ProbeReportsTheActualInstalledSdk()
    {
        var probe = new EnvironmentProbe(new TestEnvironment());
        var result = await probe.CheckAsync();
        Assert.True(result.Passed, result.Error + result.Sdk);
        Assert.StartsWith("11.", result.Sdk);
        Assert.Contains("Microsoft.AspNetCore.App", result.Runtimes);
        Assert.True(File.Exists(result.Host));
    }


    [Fact]
    public void ColouringPreservesCodeAndEscapesMarkup()
    {
        using var context = new BunitContext();
        const string code = "<script>alert(\"demo\")</script>\nvar amount = 42; // Comment";
        var view = context.Render<CodeBlock>(p => p.Add(x => x.Code, code).Add(x => x.Language, "csharp"));
        Assert.Equal(code, view.Find("code").TextContent);
        Assert.Empty(view.FindAll("script"));
        Assert.True(view.FindAll("code span").Count > 2);
        view.Render(p => p.Add(x => x.Code, "{\"total\": 3, \"ok\": true}"));
        Assert.Equal("{\"total\": 3, \"ok\": true}", view.Find("code").TextContent);
    }

    [Fact]
    public void ReferencePanelShowsExactSourceWithColourTokens()
    {
        using var context = new BunitContext();
        var view = context.Render<LessonGuide>();
        Assert.Equal(LessonData.Current.Sources[0].Code, view.Find(".course-source code").TextContent);
        Assert.NotEmpty(view.FindAll(".course-source code span"));
        Assert.EndsWith(".html", view.Find(".course-source-tools a").GetAttribute("href"));
    }

    private sealed class TestEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "Example";
        public string EnvironmentName { get; set; } = "Development";
        public string ContentRootPath { get; set; } = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../"));
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = "wwwroot";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    }
}

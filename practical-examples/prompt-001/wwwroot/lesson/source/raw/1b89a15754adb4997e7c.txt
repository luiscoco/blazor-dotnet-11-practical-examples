using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Example;
public record SdkProbeResult(string Host, string Sdk, string InstalledSdks, string Runtimes, string Runtime, bool Passed, string Error);
public sealed class EnvironmentProbe(IWebHostEnvironment environment)
{
    public async Task<SdkProbeResult> CheckAsync()
    {
        var root = Environment.GetEnvironmentVariable("DOTNET_ROOT") ?? Path.GetFullPath(Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), "../../.."));
        var host = Path.Combine(root, OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet");
        if (!File.Exists(host))
            host = "dotnet";
        async Task<(int Exit, string Text)> Run(string option)
        {
            var info = new ProcessStartInfo(host)
            {
                WorkingDirectory = environment.ContentRootPath,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            info.ArgumentList.Add(option);
            using var process = Process.Start(info) ?? throw new InvalidOperationException("Could not start the selected .NET host");
            var output = process.StandardOutput.ReadToEndAsync();
            var errors = process.StandardError.ReadToEndAsync();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            try
            {
                await process.WaitForExitAsync(timeout.Token);
            }
            catch (OperationCanceledException)
            {
                process.Kill(entireProcessTree: true);
                throw new TimeoutException("SDK verification timed out");
            }

            return (process.ExitCode, ((await output) + "\n" + (await errors)).Trim());
        }

        try
        {
            var sdk = await Run("--version");
            var sdks = await Run("--list-sdks");
            var runtimes = await Run("--list-runtimes");
            return new(host, sdk.Text, sdks.Text, runtimes.Text, RuntimeInformation.FrameworkDescription, sdk.Exit == 0 && sdk.Text.StartsWith("11."), "");
        }
        catch (Exception e)
        {
            return new(host, "", "", "", RuntimeInformation.FrameworkDescription, false, e.Message);
        }
    }
}

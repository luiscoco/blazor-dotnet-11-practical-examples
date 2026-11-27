namespace Example;
public class DesktopActions : INativeActions
{
    public string Device => Environment.MachineName + " · WPF";

    public Task<string> Copy(string text)
    {
        System.Windows.Clipboard.SetText(text);
        return Task.FromResult("Copied using native clipboard");
    }

    public Task<string> Pick()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog();
        return Task.FromResult(dialog.ShowDialog() == true ? dialog.FileName : "Canceled");
    }

    public Task<string> Locate() => Task.FromResult("Use a supported Windows location provider with explicit permission.");
}

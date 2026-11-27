namespace Example;
public class DesktopActions : INativeActions
{
    public string Device => Environment.MachineName + " · Windows Forms";

    public Task<string> Copy(string text)
    {
        Clipboard.SetText(text);
        return Task.FromResult("Copied using native clipboard");
    }

    public Task<string> Pick()
    {
        using var dialog = new OpenFileDialog();
        return Task.FromResult(dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : "Canceled");
    }

    public Task<string> Locate() => Task.FromResult("Use a supported Windows location provider with explicit permission.");
}

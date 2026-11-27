using System.IO;

namespace Example;
public interface INativeActions
{
    string Device { get; }

    Task<string> Copy(string text);
    Task<string> Pick();
    Task<string> Locate();
}

public class FieldNotes
{
    public string Path => System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "blazor-workshop-248-notes.txt");

    public Task Save(string note) => File.WriteAllTextAsync(Path, note);
    public async Task<string> Load() => File.Exists(Path) ? await File.ReadAllTextAsync(Path) : "";
}

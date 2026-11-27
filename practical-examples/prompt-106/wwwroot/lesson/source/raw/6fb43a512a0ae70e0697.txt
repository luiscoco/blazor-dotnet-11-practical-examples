namespace Example;
public class AttendeeDirectory(IWebHostEnvironment env)
{
    public async Task<bool> Exists(string email, CancellationToken token)
    {
        var rows = await File.ReadAllLinesAsync(Path.Combine(env.ContentRootPath, "attendees.txt"), token);
        return rows.Contains(email, StringComparer.OrdinalIgnoreCase);
    }
}

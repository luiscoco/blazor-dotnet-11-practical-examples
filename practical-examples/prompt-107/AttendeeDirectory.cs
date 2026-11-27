namespace Example;
public class AttendeeDirectory
{
    public async Task<bool> Exists(string email, CancellationToken token)
    {
        var lines = await File.ReadAllLinesAsync("attendees.txt", token);
        return lines.Contains(email, StringComparer.OrdinalIgnoreCase);
    }
}

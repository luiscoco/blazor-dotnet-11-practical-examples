namespace Example;
public static class BookingTool
{
    private static readonly SemaphoreSlim gate = new(1);
    public static async Task<string> Save(string title)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length > 120)
            throw new ArgumentException("Invalid title");
        await gate.WaitAsync();
        try
        {
            await File.AppendAllTextAsync("approved-bookings.jsonl", System.Text.Json.JsonSerializer.Serialize(new { title, created = DateTimeOffset.UtcNow }) + Environment.NewLine);
            return "Booking recorded in approved-bookings.jsonl";
        }
        finally
        {
            gate.Release();
        }
    }
}

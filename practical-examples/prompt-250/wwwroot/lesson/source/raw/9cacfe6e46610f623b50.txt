using System.Net.Http.Json;
using System.Text.Json;

namespace Example;
public interface ISyncService
{
    Task Queue(string note);
    Task<string> Flush();
}

public class SyncService : ISyncService
{
    private readonly SemaphoreSlim gate = new(1);
    private string Path => System.IO.Path.Combine(FileSystem.AppDataDirectory, "sync-outbox.json");

    private record Change(Guid OperationId, string Name, int Version);
    public async Task Queue(string note)
    {
        await gate.WaitAsync();
        try
        {
            var rows = File.Exists(Path) ? JsonSerializer.Deserialize<List<Change>>(await File.ReadAllTextAsync(Path))! : [];
            rows.Add(new(Guid.NewGuid(), note, 0));
            await File.WriteAllTextAsync(Path, JsonSerializer.Serialize(rows));
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task<string> Flush()
    {
        var endpoint = Environment.GetEnvironmentVariable("WORKSHOP_SYNC_URL");
        if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) || uri.Scheme != "https")
            return "Configure WORKSHOP_SYNC_URL with the real HTTPS sync backend";
        await gate.WaitAsync();
        try
        {
            var rows = File.Exists(Path) ? JsonSerializer.Deserialize<List<Change>>(await File.ReadAllTextAsync(Path))! : [];
            using var http = new HttpClient();
            while (rows.Count > 0)
            {
                using var response = await http.PostAsJsonAsync(uri, rows[0]);
                if (!response.IsSuccessStatusCode)
                    return $"Sync stopped: {(int)response.StatusCode}; outbox retained for review";
                rows.RemoveAt(0);
                await File.WriteAllTextAsync(Path, JsonSerializer.Serialize(rows));
            }

            return "Outbox synchronized";
        }
        catch (HttpRequestException)
        {
            return "Offline: outbox retained";
        }
        finally
        {
            gate.Release();
        }
    }
}

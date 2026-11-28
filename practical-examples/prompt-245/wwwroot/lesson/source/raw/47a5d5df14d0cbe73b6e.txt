namespace Example;
public class MauiActions : INativeActions
{
    public string Device => $"{DeviceInfo.Current.Manufacturer} {DeviceInfo.Current.Model} · {DeviceInfo.Current.Platform}";

    public async Task<string> Copy(string text)
    {
        await Clipboard.Default.SetTextAsync(text);
        return "Copied using native clipboard";
    }

    public async Task<string> Pick()
    {
        try
        {
            var file = await FilePicker.Default.PickAsync();
            if (file is null)
                return "Canceled";
            await using var stream = await file.OpenReadAsync();
            var endpoint = Environment.GetEnvironmentVariable("WORKSHOP_UPLOAD_URL");
            if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) || (uri.Scheme != "https" && !(uri.Scheme == "http" && uri.IsLoopback)))
                return "Set WORKSHOP_UPLOAD_URL to an HTTPS endpoint, or the local companion API on loopback.";
            var token = Environment.GetEnvironmentVariable("WORKSHOP_UPLOAD_TOKEN");
            if (string.IsNullOrWhiteSpace(token)) return "Configure WORKSHOP_UPLOAD_TOKEN in the native host environment.";
            if (stream.Length > 5000000)
                return "File exceeds the 5 MB limit";
            using var http = new HttpClient();
            http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            using var body = new MultipartFormDataContent();
            body.Add(new StreamContent(stream), "file", System.IO.Path.GetFileName(file.FileName));
            using var response = await http.PostAsync(uri, body);
            var result = await response.Content.ReadAsStringAsync();
            return response.IsSuccessStatusCode ? $"Uploaded {file.FileName}: HTTP {(int)response.StatusCode}. {result}" : $"Upload failed: HTTP {(int)response.StatusCode}";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public async Task<string> Locate()
    {
        try
        {
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
                return "Location permission denied";
            var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)));
            return location is null ? "No location available" : $"{location.Latitude}, {location.Longitude}";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
}

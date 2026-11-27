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
            return $"Selected {file.FileName}; stream length {stream.Length} bytes";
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

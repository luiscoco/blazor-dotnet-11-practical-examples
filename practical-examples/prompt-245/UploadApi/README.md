# Run the native upload exercise

The MAUI app opens the operating system's file picker, reads the selected `FileResult` as a stream, and uploads it to this bearer-authenticated API. The API stores the actual bytes and returns their size and SHA-256 hash.

In a PowerShell terminal, set a private token and start the API:

```powershell
$env:Upload__Token = Read-Host 'Enter a private demo token'
dotnet run --project UploadApi/UploadApi.csproj --urls http://localhost:63045
```

In another terminal, set the same token and start the native app using the main application's run instructions:

```powershell
$env:WORKSHOP_UPLOAD_URL = 'http://localhost:63045/upload'
$env:WORKSHOP_UPLOAD_TOKEN = Read-Host 'Enter the same private demo token'
```

Select the infographic image. A successful response displays its real filename, byte count, and hash. Tokens remain in native/server environment variables. HTTP is accepted only for a loopback development endpoint; use HTTPS for a remote endpoint. The API saves files under `uploads`, or the directory configured in `Upload__Directory`.

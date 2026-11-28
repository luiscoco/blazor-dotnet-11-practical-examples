# Run the orchestrated example

```powershell
dotnet run --project AppHost/AppHost.csproj --launch-profile course-local
```

Open the Aspire dashboard at `http://localhost:18888`. Wait for **backend** and **workshop-web** to run, then open the frontend at `http://localhost:5360` and select **Load from backend API**. The frontend calls the backend endpoint supplied by the AppHost and displays the returned bookings and revenue.

The supplied profile enables anonymous dashboard access only on localhost for this local exercise. Use authenticated HTTPS dashboard configuration for other environments. See the [official AppHost configuration reference](https://aspire.dev/app-host/configuration/?aspire-lang=csharp).

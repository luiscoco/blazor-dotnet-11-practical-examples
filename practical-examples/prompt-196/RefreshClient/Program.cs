using Microsoft.AspNetCore.SignalR.Client;

var token = Environment.GetEnvironmentVariable("WORKSHOP_ACCESS_TOKEN") ?? throw new InvalidOperationException("Set a valid token from your real OIDC provider");
await using var connection = new HubConnectionBuilder().WithUrl(args.Length > 0 ? args[0] : "http://localhost:5296/workshop", o => o.AccessTokenProvider = () => Task.FromResult<string?>(token)).Build();
await connection.StartAsync();
Console.WriteLine("Connected. Set WORKSHOP_REFRESHED_TOKEN before starting this client, then press Enter to refresh authentication.");
Console.ReadLine();
token = Environment.GetEnvironmentVariable("WORKSHOP_REFRESHED_TOKEN") ?? throw new InvalidOperationException("Set WORKSHOP_REFRESHED_TOKEN");
await connection.RefreshAuthenticationAsync();
Console.WriteLine("Authentication refreshed on the existing connection.");

using Example;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").AddEnvironmentVariables().Build();
using var client = Foundry.Create(config);
var text = "";
await foreach (var update in client.GetStreamingResponseAsync("Reply with exactly: Azure streaming verified"))
    text += update.Text;
if (!text.Contains("verified", StringComparison.OrdinalIgnoreCase))
    throw new Exception("Unexpected provider response");
Console.WriteLine("PASS: .NET IChatClient streamed a response from the configured Azure Responses deployment.");

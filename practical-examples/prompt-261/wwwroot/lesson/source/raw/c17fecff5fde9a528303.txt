#pragma warning disable OPENAI001 // Pinned Responses SDK adapter is experimental.

using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace Example;
public static class Foundry
{
    public static IChatClient Create(IConfiguration config)
    {
        var key = config["Foundry:ApiKey"] ?? throw new InvalidOperationException("Configure Foundry:ApiKey in server environment or run through Run-Example.ps1 with the encrypted local credential.");
        var endpoint = config["Foundry:Endpoint"] ?? throw new InvalidOperationException("Configure Foundry:Endpoint");
        var model = config["Foundry:Deployment"] ?? throw new InvalidOperationException("Configure Foundry:Deployment");
        var uri = new Uri(endpoint);
        if (uri.Scheme != "https")
            throw new InvalidOperationException("Foundry endpoint must use HTTPS");
        var client = new OpenAIClient(new ApiKeyCredential(key), new OpenAIClientOptions { Endpoint = new Uri(uri, "/openai/v1/") });
        return client.GetResponsesClient().AsIChatClient(model);
    }
}

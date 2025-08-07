using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol.Client;
using System.Text.Json;

var services = new ServiceCollection();
services.AddSingleton(sp =>
{
    return McpClientFactory.CreateAsync(
        new SseClientTransport(new()
        {
            Endpoint = new("https://learn.microsoft.com/api/mcp")
        }));
});

var serviceProvider = services.BuildServiceProvider();

var createClient = serviceProvider.GetRequiredService<Task<IMcpClient>>();
await using var client = await createClient;
var tools = await client.ListToolsAsync();
foreach (var tool in tools)
{
    Console.WriteLine($"Tool: {tool.Name}");
    Console.WriteLine($"Description: {tool.Description}");
    Console.WriteLine();
}

var searchTool = tools.FirstOrDefault(t => t.Name == "microsoft_docs_search") ?? throw new InvalidOperationException();
object? result = await searchTool.InvokeAsync(new() { ["query"] = "Azure OpenAI Model list" });
if (result is JsonElement jsonElement)
{
    // Deserialize using DocsSearchResult class
    var searchResult = JsonSerializer.Deserialize<DocsSearchResult>(jsonElement);

    Console.WriteLine("Search Results:");
    Console.WriteLine($"Is Error: {searchResult?.IsError}");

    if (searchResult?.Content != null)
    {
        foreach (var content in searchResult.Content)
        {
            Console.WriteLine($"Type: {content.Type}");
            Console.WriteLine($"Content Length: {content.Text.Length} characters");
            Console.WriteLine($"First 200 characters: {content.Text[..Math.Min(200, content.Text.Length)]}...");
            Console.WriteLine();
        }
    }
}
else
{
    Console.WriteLine("Unexpected result type: " + result);
}

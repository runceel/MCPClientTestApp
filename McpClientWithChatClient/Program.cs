using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Client;
using McpClientWithChatClient;

var services = new ServiceCollection();

services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build());

services.AddTransient(sp =>
{
    return McpClientFactory.CreateAsync(
        new SseClientTransport(new()
        {
            Endpoint = new("https://learn.microsoft.com/api/mcp")
        }));
});

services.AddLogging(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Trace));
services.AddChatClient(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var aoaiEndpoint = configuration["AzureOpenAI:Endpoint"];
    Validate.NotNullOrEmpty(aoaiEndpoint);
    var deploymentName = configuration["AzureOpenAI:DeploymentName"] ?? "gpt-4.1";

    var aoaiClient = new AzureOpenAIClient(
        new Uri(aoaiEndpoint),
        new AzureCliCredential());
    return aoaiClient.GetChatClient(deploymentName).AsIChatClient();
}).UseFunctionInvocation().UseLogging();

var serviceProvider = services.BuildServiceProvider();

var createClient = serviceProvider.GetRequiredService<Task<IMcpClient>>();
await using var client = await createClient;
var tools = await client.ListToolsAsync();

var chatClient = serviceProvider.GetRequiredService<IChatClient>();

var chatOptions = new ChatOptions
{
    ToolMode = ChatToolMode.Auto,
    Tools = [.. tools],
};

var response = await chatClient.GetResponseAsync(
    "Azure OpenAI で gpt-4.1 は東日本リージョンで使用可能ですか？",
    chatOptions);
Console.WriteLine(response.Text);

using Microsoft.Extensions.AI;
using MCPClientTestApp.Web.Components;
using Azure.Identity;
using Azure.AI.OpenAI;
using ModelContextProtocol.Client;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddTransient(sp =>
{
    return McpClientFactory.CreateAsync(
        new SseClientTransport(new()
        {
            Endpoint = new("https://learn.microsoft.com/api/mcp")
        }));
});


var azureOpenAi = new AzureOpenAIClient(
    new Uri(builder.Configuration["AzureOpenAI:Endpoint"] ?? throw new InvalidOperationException("Missing configuration: AzureOpenAi:Endpoint. See the README for details.")),
    new DefaultAzureCredential());
var chatClient = azureOpenAi.GetChatClient("gpt-4.1").AsIChatClient();

builder.Services.AddChatClient(chatClient).UseFunctionInvocation().UseLogging();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.UseStaticFiles();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

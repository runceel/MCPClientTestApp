using System.Text.Json.Serialization;

namespace MCPClientTestApp;

public class DocsSearchResult
{
    [JsonPropertyName("content")]
    public DocsContent[] Content { get; set; } = [];

    [JsonPropertyName("isError")]
    public bool IsError { get; set; }
}

public class DocsContent
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}
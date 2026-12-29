using System.Text.Json.Serialization;

namespace Ollama.Client.Models.Chat
{
    public class OllamaToolCallFunction
    {
        [JsonPropertyName("name")]
        public required string Name { get; set; }

        [JsonPropertyName("arguments")]
        public required Dictionary<string, object> Arguments { get; set; }
    }
}

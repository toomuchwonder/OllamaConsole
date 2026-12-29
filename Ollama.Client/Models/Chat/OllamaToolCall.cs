using System.Text.Json.Serialization;

namespace Ollama.Client.Models.Chat
{
    public class OllamaToolCall
    {
        [JsonPropertyName("function")]
        public required OllamaToolCallFunction Function { get; set; }
    }
}

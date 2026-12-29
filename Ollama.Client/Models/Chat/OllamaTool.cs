using System.Text.Json.Serialization;

namespace Ollama.Client.Models.Chat
{
    public class OllamaTool
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "function";

        [JsonPropertyName("function")]
        public required OllamaFunctionDefinition Function { get; set; }
    }
}

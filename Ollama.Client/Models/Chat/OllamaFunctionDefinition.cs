using System.Text.Json.Serialization;

namespace Ollama.Client.Models.Chat
{
    public class OllamaFunctionDefinition
    {
        [JsonPropertyName("name")]
        public required string Name { get; set; }

        [JsonPropertyName("description")]
        public required string Description { get; set; }

        [JsonPropertyName("parameters")]
        public required OllamaFunctionParameters Parameters { get; set; }
    }
}

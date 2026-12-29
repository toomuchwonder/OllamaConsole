using System.Text.Json.Serialization;

namespace Ollama.Client.Models.Chat
{
    public class OllamaFunctionParameters
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "object";

        [JsonPropertyName("properties")]
        public required Dictionary<string, OllamaPropertySchema> Properties { get; set; }

        [JsonPropertyName("required")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IEnumerable<string>? Required { get; set; }
    }
}

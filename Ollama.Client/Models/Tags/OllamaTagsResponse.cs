using System.Text.Json.Serialization;

namespace Ollama.Client.Models.Tags
{
    public class OllamaTagsResponse
    {
        [JsonPropertyName("models")]
        public List<OllamaModelInfo> Models { get; set; } = [];
    }
}

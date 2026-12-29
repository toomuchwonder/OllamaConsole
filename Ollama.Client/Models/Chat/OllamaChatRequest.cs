using Ollama.Client.Models.Tags;
using System.Text.Json.Serialization;

namespace Ollama.Client.Models.Chat
{
    public class OllamaChatRequest
    {
        [JsonPropertyName("model")]
        public required string Model { get; set; }

        [JsonPropertyName("messages")]
        public required IEnumerable<OllamaChatMessage> Messages { get; set; }

        [JsonPropertyName("tools")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IEnumerable<OllamaTool>? Tools { get; set; }

        /// <summary>
        /// Accepts "json" or a JSON Schema object for structured outputs.
        /// </summary>
        [JsonPropertyName("format")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public object? Format { get; set; }

        [JsonPropertyName("options")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public OllamaModelOptions? Options { get; set; }

        /// <summary>
        /// Defaults to true on the Ollama server if omitted.
        /// </summary>
        [JsonPropertyName("stream")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Stream { get; set; }

        /// <summary>
        /// Controls how long the model stays loaded in memory (e.g., "5m", "0", "-1").
        /// </summary>
        [JsonPropertyName("keep_alive")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? KeepAlive { get; set; }

        /// <summary>
        /// Enables or disables reasoning traces for thinking models.
        /// </summary>
        [JsonPropertyName("think")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Think { get; set; }
    }
}

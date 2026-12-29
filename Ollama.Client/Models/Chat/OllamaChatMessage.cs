using System.Text.Json.Serialization;

namespace Ollama.Client.Models.Chat
{
    public class OllamaChatMessage
    {
        /// <summary>
        /// Typically "system", "user", "assistant", or "tool".
        /// </summary>
        [JsonPropertyName("role")]
        public required string Role { get; set; }

        [JsonPropertyName("content")]
        public required string Content { get; set; }

        /// <summary>
        /// Optional list of base64-encoded images for multimodal models.
        /// </summary>
        [JsonPropertyName("images")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IEnumerable<string>? Images { get; set; }

        [JsonPropertyName("tool_calls")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IEnumerable<OllamaToolCall>? ToolCalls { get; set; }
    }
}

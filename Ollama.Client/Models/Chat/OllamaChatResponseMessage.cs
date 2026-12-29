using System.Text.Json.Serialization;

namespace Ollama.Client.Models.Chat
{
    public class OllamaChatResponseMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = "assistant";

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Populated by reasoning models when thinking output is enabled.
        /// </summary>
        [JsonPropertyName("thinking")]
        public string? Thinking { get; set; }

        /// <summary>
        /// Populated when the model invokes one or more provided tools.
        /// </summary>
        [JsonPropertyName("tool_calls")]
        public List<OllamaToolCall>? ToolCalls { get; set; }
    }
}

using Ollama.Client.Models.Tags;
using System.Text.Json.Serialization;

namespace Ollama.Client.Models.Generate
{
    public class OllamaGenerateRequest
    {
        [JsonPropertyName("model")]
        public required string Model { get; set; }

        [JsonPropertyName("prompt")]
        public required string Prompt { get; set; }

        /// <summary>
        /// Text appended after the model's generated response (used for code fill-in-the-middle).
        /// </summary>
        [JsonPropertyName("suffix")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Suffix { get; set; }

        /// <summary>
        /// Optional list of base64-encoded images for multimodal models.
        /// </summary>
        [JsonPropertyName("images")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<string>? Images { get; set; }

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
        /// Overrides the system message defined in the model's Modelfile.
        /// </summary>
        [JsonPropertyName("system")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? System { get; set; }

        /// <summary>
        /// Overrides the full prompt template defined in the model's Modelfile.
        /// </summary>
        [JsonPropertyName("template")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Template { get; set; }

        /// <summary>
        /// Defaults to true on the Ollama server if omitted.
        /// </summary>
        [JsonPropertyName("stream")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Stream { get; set; }

        /// <summary>
        /// If true, bypasses prompt templating so you can pass a raw formatted prompt.
        /// </summary>
        [JsonPropertyName("raw")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Raw { get; set; }

        /// <summary>
        /// Controls how long the model stays loaded in memory (e.g., "5m", "0", "-1").
        /// </summary>
        [JsonPropertyName("keep_alive")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? KeepAlive { get; set; }

        /// <summary>
        /// Enables or disables reasoning traces for thinking models (accepts bool or string like "low", "medium", "high").
        /// </summary>
        [JsonPropertyName("think")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public object? Think { get; set; }

        [JsonPropertyName("logprobs")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Logprobs { get; set; }

        [JsonPropertyName("top_logprobs")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? TopLogprobs { get; set; }
    }
}
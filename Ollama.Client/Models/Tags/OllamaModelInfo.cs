using System.Text.Json.Serialization;

namespace Ollama.Client.Models.Tags
{
    public class OllamaModelInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        /// <summary>
        /// Present when the entry references a remote or cloud-hosted model.
        /// </summary>
        [JsonPropertyName("remote_model")]
        public string? RemoteModel { get; set; }

        /// <summary>
        /// Present when the entry references a remote host.
        /// </summary>
        [JsonPropertyName("remote_host")]
        public string? RemoteHost { get; set; }

        [JsonPropertyName("modified_at")]
        public DateTimeOffset ModifiedAt { get; set; }

        /// <summary>
        /// Model size on disk in bytes.
        /// </summary>
        [JsonPropertyName("size")]
        public long Size { get; set; }

        [JsonPropertyName("digest")]
        public string Digest { get; set; } = string.Empty;

        [JsonPropertyName("details")]
        public OllamaModelDetails? Details { get; set; }
    }

}

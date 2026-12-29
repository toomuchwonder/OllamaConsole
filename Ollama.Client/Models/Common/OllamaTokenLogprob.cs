using System.Text.Json.Serialization;

namespace Ollama.Client.Models.Common
{
    public class OllamaTokenLogprob
    {
        [JsonPropertyName("token")]
        public string Token { get; set; } = string.Empty;

        [JsonPropertyName("logprob")]
        public double Logprob { get; set; }

        [JsonPropertyName("bytes")]
        public List<int>? Bytes { get; set; }

        [JsonPropertyName("top_logprobs")]
        public List<OllamaTokenLogprob>? TopLogprobs { get; set; }
    }
}

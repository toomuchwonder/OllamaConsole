using Ollama.Client.Models.Chat;
using Ollama.Client.Models.Generate;
using Ollama.Client.Models.Tags;

namespace Ollama.Client.Interfaces
{
    public interface IOllamaClient
    {
        Task<OllamaChatResponse?> Chat(OllamaChatRequest ollamaRequest, CancellationToken cancellationToken);
        Task<OllamaChatChunk?> StreamChat(OllamaChatRequest ollamaRequest, CancellationToken cancellationToken);

        Task<OllamaTagsResponse?> GetModels(CancellationToken cancellationToken);
        Task<OllamaGenerateResponse?> Generate(OllamaGenerateRequest ollamaRequest, CancellationToken cancellationToken);

        public event EventHandler<OllamaChatChunk>? ChatChunkReceived;

        string Host { get; set; }
        int Port { get; set; }
        int TimeoutSeconds { get; set; }

        string BuildBaseURL();
    }
}

using Ollama.Client.Interfaces;
using Ollama.Client.Models.Chat;
using Ollama.Client.Models.Generate;
using Ollama.Client.Models.Tags;
using System.Text;
using System.Text.Json;

namespace Ollama.Client.Client
{
    public class OllamaClient : IOllamaClient
    {
        public async Task<OllamaChatResponse?> Chat(OllamaChatRequest ollamaRequest, CancellationToken cancellationToken)
        {
            StringContent content = SerializeRequestObject(ollamaRequest);

            HttpRequestMessage httpRequest = new()
            {
                Method = HttpMethod.Post,
                Content = content,
                RequestUri = new Uri($"/api/chat", UriKind.Relative)
            };
            httpRequest.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

            string? responseData = await SendRequest(httpRequest, cancellationToken);

            if (string.IsNullOrEmpty(responseData))
            {
                return null;
            }

            OllamaChatResponse? response = System.Text.Json.JsonSerializer.Deserialize<OllamaChatResponse>(responseData);
            return response;
        }

        public async Task<OllamaChatChunk?> StreamChat(OllamaChatRequest ollamaRequest, CancellationToken cancellationToken)
        {
            ollamaRequest.Stream = true;
            StringContent content = SerializeRequestObject(ollamaRequest);

            HttpRequestMessage httpRequest = new()
            {
                Method = HttpMethod.Post,
                Content = content,
                RequestUri = new Uri($"/api/chat", UriKind.Relative)

            };
            httpRequest.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

            HttpClient httpClient = await CreateHttpClientAsync(BuildBaseURL(), cancellationToken);

            using var httpResponse = await httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead);

            if (!httpResponse.IsSuccessStatusCode)
            {
                string? responseData = await httpResponse.Content.ReadAsStringAsync();

                OllamaChatChunk? responseChunk = System.Text.Json.JsonSerializer.Deserialize<OllamaChatChunk>(responseData.ToString());
                return responseChunk;
            }

            await using var stream = await httpResponse.Content.ReadAsStreamAsync();
            using var reader = new StreamReader(stream);

            while (await reader.ReadLineAsync() is { } line)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var chunk = JsonSerializer.Deserialize<OllamaChatChunk>(line);
                
                if (chunk is null)
                {
                    continue;
                }

                if (ChatChunkReceived is not null)
                {                  
                    ChatChunkReceived?.Invoke(this, chunk);
                }

                if (!string.IsNullOrEmpty(chunk.Error))
                {
                    return chunk;
                }

                if (chunk.Done)
                {
                    return chunk;
                }
            }

            return null;
        }

        public async Task<OllamaGenerateResponse?> Generate(OllamaGenerateRequest ollamaRequest, CancellationToken cancellationToken)
        {
            StringContent content = SerializeRequestObject(ollamaRequest);

            HttpRequestMessage httpRequest = new()
            {
                Method = HttpMethod.Post,
                Content = content,
                RequestUri = new Uri($"/api/generate", UriKind.Relative)
            };
            httpRequest.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

            string? responseData = await SendRequest(httpRequest, cancellationToken);

            if (string.IsNullOrEmpty(responseData))
            {
                return null;
            }

            OllamaGenerateResponse? response = System.Text.Json.JsonSerializer.Deserialize<OllamaGenerateResponse>(responseData);
            return response;
        }

        public async Task<OllamaTagsResponse?> GetModels(CancellationToken cancellationToken)
        {
            HttpRequestMessage httpRequest = new()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"/api/tags", UriKind.Relative)
            };
            httpRequest.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

            string? responseData = await SendRequest(httpRequest, cancellationToken);

            if (string.IsNullOrEmpty(responseData))
            {
                return null;
            }

            OllamaTagsResponse? response = System.Text.Json.JsonSerializer.Deserialize<OllamaTagsResponse>(responseData);
            return response;
        }

        public event EventHandler<OllamaChatChunk>? ChatChunkReceived;

        public string Host { get; set; } = "localhost";
        public int Port { get; set; } = 11434; // 9931 for llama.cpp

        public int TimeoutSeconds { get; set; } = 300;

        public string BuildBaseURL()
        {
            return $"http://{Host}:{Port}";
        }

        private async Task<string?> SendRequest(HttpRequestMessage httpRequest, CancellationToken cancellationToken)
        {
            HttpClient httpClient = await CreateHttpClientAsync(BuildBaseURL(), cancellationToken);

            HttpResponseMessage? httpResponse = await httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

            string? responseData = await httpResponse.Content.ReadAsStringAsync();

            if (httpResponse == null)
            {
                throw new HttpRequestException("Ollama returned an error: Response is null");
            }
            else if (!httpResponse.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Ollama returned {(int)httpResponse.StatusCode}: {responseData}");
            }

            return responseData;
        }

        private StringContent SerializeRequestObject<T>(T request)
        {
            string json = System.Text.Json.JsonSerializer.Serialize(request);

            return new StringContent(json, System.Text.Encoding.UTF8,"application/json");
        }

        private async Task<HttpClient> CreateHttpClientAsync(string baseUrl, CancellationToken cancellationToken)
        {
            var httpClient = new HttpClient()
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(TimeoutSeconds),
            };
            return httpClient;
        }
    }
}

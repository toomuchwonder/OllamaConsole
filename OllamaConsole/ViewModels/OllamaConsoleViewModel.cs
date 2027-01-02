using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Ollama.Client.Interfaces;
using Ollama.Client.Models.Chat;
using Ollama.Client.Models.Tags;
using OllamaConsole.Models;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Windows.Input;

namespace OllamaConsole.ViewModels
{
    public partial class OllamaConsoleViewModel : ObservableObject
    {
        #region Construction and Initalisation
        public OllamaConsoleViewModel(IOllamaClient ollamaClient)
        {
            _ollamaClient = ollamaClient ?? throw new ArgumentNullException(nameof(ollamaClient));
            _ollamaClient.ChatChunkReceived += StreamedChatChunkReceived;
            Timeout = _ollamaClient.TimeoutSeconds;
            Host = _ollamaClient.Host;
            Port = _ollamaClient.Port;

            ReloadModelsCommand = new AsyncRelayCommand(ReloadModels);
            ClearMessagesCommand = new RelayCommand(ClearMessages);
            ChatCommand = new RelayCommand(Chat);
            StartupCommand = new AsyncRelayCommand(Startup);
        }

        private async Task Startup()
        {
            await LoadModels();
        }

        private async Task LoadModels()
        {
            CancellationTokenSource cancellationTokenSource = new();
            OllamaTagsResponse? models = await _ollamaClient.GetModels(cancellationTokenSource.Token);
            if (models == null || models.Models == null)
            {
                return;
            }
            Models.Clear();
            foreach (var model in models.Models)
            {
                if (model != null && !string.IsNullOrEmpty(model.Name))
                {
                    Models.Add(new ()
                    {
                        Model = model.Model,
                        Name = model.Name,
                        ModifiedDate = model.ModifiedAt,
                        Size = model.Size,
                        ParameterSize = model.Details?.ParameterSize ?? string.Empty,
                        QuantizationLevel = model.Details?.QuantizationLevel ?? string.Empty
                    });
                }
            }
        }
        #endregion // Construction and Initalisation

        #region Public Properties
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Ready))]
        public partial ObservableCollection<OllamaModel> Models { get; set; } = new();

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Ready))]
        public partial OllamaModel? SelectedModel { get; set; }

        [ObservableProperty]
        public partial ObservableCollection<ChatMessage> Messages { get; set;  } = new();

        [ObservableProperty]
        public partial string InputText { get; set; } = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Ready))]
        public partial bool Busy { get; private set; }

        [ObservableProperty]
        public partial string Host { get; set; }

        [ObservableProperty]
        public partial int Port { get; set; }

        [ObservableProperty]
        public partial int Timeout { get; set; }

        public bool Ready => !Busy && (Models.Count > 0) && (SelectedModel != null);
        #endregion  // Public properties

        #region Commands and Events
        public ICommand StartupCommand { get; }
        public ICommand ChatCommand { get; }
        public ICommand ReloadModelsCommand { get; }
        public ICommand ClearMessagesCommand { get; }

        public event EventHandler? ChatComplete;
        #endregion Commands and Events

        #region Ollama Client and sync methods
        private readonly IOllamaClient _ollamaClient;

        partial void OnHostChanged(string value)
        {
            _ollamaClient.Host = value;
        }

        partial void OnPortChanged(int value)
        {
            _ollamaClient.Port = value;
        }

        partial void OnTimeoutChanged(int value)
        {
            _ollamaClient.TimeoutSeconds = value;
        }
        #endregion // Ollama Client and sync methods

        #region Implementation and Logic
        private ChatMessage? _streamingUserMessage;
        private ChatMessage? _streamingAssistantMessage;

        private string MessageRoleToString(MessageRole role)
        {
            switch (role)
            {
                case OllamaConsole.Models.MessageRole.User:
                    return "user";
                case OllamaConsole.Models.MessageRole.System:
                    return "system";
                case OllamaConsole.Models.MessageRole.Assistant:
                    return "assistant";
                default:
                    return string.Empty;
            }
        }

        private IEnumerable<OllamaChatMessage> BuildChatMessages()
        {
            IList<OllamaChatMessage> messages = Messages.Where(m => m.Role != OllamaConsole.Models.MessageRole.Error) .Select((message, index) => new OllamaChatMessage
            {
                Role = MessageRoleToString(message.Role),
                Content = message?.Content ?? string.Empty
            }).ToList();

            messages.Add(new Ollama.Client.Models.Chat.OllamaChatMessage
            {
                Role = MessageRoleToString(MessageRole.User),
                Content = InputText
            });

            return messages;
        }

        private async void Chat()
        {
            if (SelectedModel == null)
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(InputText))
            {
                return;
            }

            try
            {
                Busy = true;

                OllamaChatRequest chatRequest = new OllamaChatRequest
                {
                    Model = SelectedModel?.Model ?? string.Empty,
                    Messages = BuildChatMessages(),
                    Stream = false,
                    KeepAlive = "0",
                    Options = new()
                    {
                    }
                };

                CancellationTokenSource cancellationTokenSource = new ();

                _streamingUserMessage = new ChatMessage { Role = MessageRole.User, Content = InputText, CreatedAt = DateTime.Now };
                Messages.Add(_streamingUserMessage);

                _streamingAssistantMessage = new ChatMessage { Role = MessageRole.Assistant, Content = string.Empty, CreatedAt = DateTime.Now };

                OllamaChatChunk? response = await _ollamaClient.StreamChat(chatRequest, cancellationTokenSource.Token);
               
                if (response == null)
                {
                    return;
                }

                if (!Messages.Contains(_streamingAssistantMessage))
                {
                    Messages.Add(_streamingAssistantMessage);
                }

                _streamingAssistantMessage.CreatedAt = response.CreatedAt;
                _streamingAssistantMessage.LoadDuration = response.LoadDuration;
                _streamingAssistantMessage.PromptEvalDuration = response.PromptEvalDuration;
                _streamingAssistantMessage.EvalDuration = response.EvalDuration;
                _streamingAssistantMessage.TotalDuration = response.TotalDuration;
                _streamingAssistantMessage.EvalCount = response.EvalCount;

                InputText = string.Empty;

                // TODO - Deal with a successful completion but no content.
                // Remove both messages?
                // Add the assistant message with placeholder <No content>?
            }
            catch (TaskCanceledException ex)
            {
                Messages.Add(new ChatMessage { Role = MessageRole.Error, Content = ex.Message, CreatedAt = DateTime.Now });
            }
            catch (HttpRequestException ex)
            {
                Messages.Add(new ChatMessage { Role = MessageRole.Error, Content = ex.Message, CreatedAt = DateTime.Now });
            }
            catch (HttpIOException ex)
            {
                Messages.Add(new ChatMessage { Role = MessageRole.Error, Content = ex.Message, CreatedAt = DateTime.Now });
            }
            finally
            {
                RemoveLastMessageAndResponseIfEmpty();

                Busy = false;
                _streamingUserMessage = null;
                _streamingAssistantMessage = null;

                if (ChatComplete is not null)
                {
                    ChatComplete(this, EventArgs.Empty);
                }
            }
        }
       
        private async Task ReloadModels()
        {
            try
            {
                Busy = true;

                SelectedModel = null;

                await LoadModels();
            }
            finally
            {
                Busy = false;
            }
        }

        private void ClearMessages()
        {
            Messages.Clear();
        }

        private void RemoveLastMessageAndResponseIfEmpty()
        {
            if ((_streamingAssistantMessage != null) && Messages.Contains(_streamingAssistantMessage) && string.IsNullOrEmpty(_streamingAssistantMessage.Content))
            {
                // If both the user message and assistant message have been added
                // but no content has been received, remove both
                if ((_streamingUserMessage!= null) && Messages.Contains(_streamingUserMessage))
                {
                    Messages.Remove(_streamingUserMessage);
                }
                Messages.Remove(_streamingAssistantMessage);
            }
            else if ((_streamingAssistantMessage != null) && !Messages.Contains(_streamingAssistantMessage))
            {
                // If only the user message has been added remove it.
                // The assistant message doesn't get added until content is received.
                if ((_streamingUserMessage != null) && Messages.Contains(_streamingUserMessage))
                {
                    Messages.Remove(_streamingUserMessage);
                }
            }
        }

        private void StreamedChatChunkReceived(object? sender, OllamaChatChunk chunk)
        {
            if (chunk == null)
            {
                return;
            }
            if (!string.IsNullOrEmpty(chunk.Error))
            {
                Messages.Add(new ChatMessage { Role = MessageRole.Error, Content = chunk.Error });
                return;
            }
            if ((chunk.Message != null) && !string.IsNullOrEmpty(chunk.Message.Content))
            {
                if (_streamingAssistantMessage != null)
                {
                    _streamingAssistantMessage.Content += chunk.Message.Content;

                    if (!Messages.Contains(_streamingAssistantMessage))
                    {
                        Messages.Add(_streamingAssistantMessage);
                    }
                }
            }
        }
        #endregion // Implementation and Logic
    }
}

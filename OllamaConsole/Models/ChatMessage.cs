using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace OllamaConsole.Models
{
    public partial class ChatMessage : ObservableObject
    {
        public ChatMessage()
        {
            CopyCommand = new RelayCommand(CopyToClipboard);
        }

        [ObservableProperty]
        public partial MessageRole Role { get; set; }
        [ObservableProperty]
        public partial string? Content { get; set; }

        public string Summary 
        { 
            get 
            {
                const long nsInMS = 1000 * 1000;

                StringBuilder builder = new();

                builder.Append($"Created at {CreatedAt}\r\n");
                if (LoadDuration is not null) builder.Append($"Load Duration: {LoadDuration / nsInMS} ms\r\n");
                if (PromptEvalDuration is not null) builder.Append($"Prompt Eval Duration: {PromptEvalDuration / nsInMS} ms\r\n");
                if (EvalDuration is not null) builder.Append($"Eval Duration: {EvalDuration / nsInMS} ms\r\n");
                if (TotalDuration is not null) builder.Append($"Total Duration: {TotalDuration / nsInMS} ms\r\n");
                if (EvalCount is not null) builder.Append($"Eval Count: {EvalCount}");

                return builder.ToString();
            }
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Summary))]
        public partial DateTimeOffset? CreatedAt { get; set; }
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Summary))]
        public partial long? LoadDuration { get; set; }
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Summary))]
        public partial long? PromptEvalDuration { get; set; }
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Summary))]
        public partial long? EvalDuration { get; set; }
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Summary))]
        public partial long? TotalDuration { get; set; }
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Summary))]
        public partial int? EvalCount { get; set; }

        public ICommand CopyCommand { get; }

        private void CopyToClipboard()
        {
            if (!string.IsNullOrEmpty(Content))
            {
                Clipboard.SetText(Content);
            }
        }
    }
}

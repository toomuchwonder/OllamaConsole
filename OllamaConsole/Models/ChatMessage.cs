using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using System.Windows.Controls.Primitives;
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
                if (Role == MessageRole.Assistant)
                {
                    return $"Created at {CreatedAt}\r\nLoad Duration: {LoadDuration / nsInMS} ms\r\n"
                         + $"Prompt Eval Duration: {PromptEvalDuration / nsInMS} ms\r\n"
                         + $"Eval Duration: {EvalDuration / nsInMS} ms\r\n"
                         + $"Total Duration: {TotalDuration / nsInMS} ms\r\n"
                         + $"Eval Count: {EvalCount}";
                }
                else
                {
                    return $"Created at {CreatedAt}\r\nLoad Duration: {LoadDuration / nsInMS} ms";
                }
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

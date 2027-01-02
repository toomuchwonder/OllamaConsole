using Ollama.Client.Client;
using OllamaConsole.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace OllamaConsole
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            DataContext = viewModel;
            viewModel.ChatComplete += (sender, e) => InputTextBox.Focus();
            InitializeComponent();
        }
        private readonly OllamaConsoleViewModel viewModel = new(new OllamaClient());

        private bool ScrolledToEnd = true;

        private void MessagesScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (ScrolledToEnd)
            {
                if (e.ExtentHeightChange > 0 && sender is ScrollViewer scrollViewer)
                {
                    scrollViewer.ScrollToEnd();
                    ScrolledToEnd = true;
                }
            }
            ScrolledToEnd = ((e.VerticalOffset + e.ViewportHeight) == e.ExtentHeight);
        }
    };
}

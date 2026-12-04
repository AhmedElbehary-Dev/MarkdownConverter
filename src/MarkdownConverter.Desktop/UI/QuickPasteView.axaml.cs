using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MarkdownConverter.ViewModels;

namespace MarkdownConverter.Desktop.UI
{
    public partial class QuickPasteView : UserControl, System.IDisposable
    {
        public QuickPasteView()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public QuickPasteView(QuickPasteViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }

        public void Dispose() => (DataContext as System.IDisposable)?.Dispose();
    }
}


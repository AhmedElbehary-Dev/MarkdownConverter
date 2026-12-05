using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MarkdownConverter.ViewModels;

namespace MarkdownConverter.Desktop.UI;

public partial class HistoryView : UserControl
{
    public HistoryView()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public HistoryView(HistoryViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    public HistoryViewModel? ViewModel => DataContext as HistoryViewModel;
}

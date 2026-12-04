using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using MarkdownConverter.Desktop.Services;
using MarkdownConverter.Services;
using MarkdownConverter.ViewModels;

namespace MarkdownConverter.Desktop.UI;

public partial class PdfCompressorView : UserControl
{
    public PdfCompressorView()
    {
        InitializeComponent();

        var platformServices = new AvaloniaUiPlatformServices(() => TopLevel.GetTopLevel(this) as Window);
        var compressorService = new PdfCompressorService();
        var viewModel = new PdfCompressorViewModel(compressorService, platformServices);

        DataContext = viewModel;
    }
}


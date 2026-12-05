using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using MarkdownConverter.Desktop.Services;
using MarkdownConverter.Services;
using MarkdownConverter.ViewModels;
using System;

namespace MarkdownConverter.Desktop.UI;

public partial class PdfCompressorView : UserControl
{
    public PdfCompressorView() : this(MainWindowOwnerProvider.GetMainWindow)
    {
    }

    public PdfCompressorView(Func<Window?> getOwner, OperationHistoryService? operationHistory = null)
    {
        ArgumentNullException.ThrowIfNull(getOwner);
        InitializeComponent();

        var platformServices = new AvaloniaUiPlatformServices(getOwner);
        var compressorService = new PdfCompressorService();
        var viewModel = new PdfCompressorViewModel(compressorService, platformServices, operationHistory);

        DataContext = viewModel;
    }
}


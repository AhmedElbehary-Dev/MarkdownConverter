using Avalonia.Controls;
using System;

namespace MarkdownConverter.Desktop.UI;

public partial class OverviewDashboardView : UserControl
{
    public OverviewDashboardView() : this(null)
    {
    }

    public OverviewDashboardView(Action<string>? navigate)
    {
        InitializeComponent();
        if (navigate is null)
        {
            return;
        }

        this.FindControl<ToolCard>("MarkdownCard")!.Clicked += (_, _) => navigate("markdown");
        this.FindControl<ToolCard>("QuickPasteCard")!.Clicked += (_, _) => navigate("quickpaste");
        this.FindControl<ToolCard>("ImageToPdfCard")!.Clicked += (_, _) => navigate("imagepdf");
        this.FindControl<ToolCard>("CompressorCard")!.Clicked += (_, _) => navigate("compressor");
    }
}

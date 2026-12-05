using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace MarkdownConverter.Desktop.UI;

public partial class ToolCard : UserControl
{
    public static readonly StyledProperty<string> IconSourceProperty =
        AvaloniaProperty.Register<ToolCard, string>(nameof(IconSource), string.Empty);
    public static readonly StyledProperty<string> IconSurfaceProperty =
        AvaloniaProperty.Register<ToolCard, string>(nameof(IconSurface), "#29263C");
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<ToolCard, string>(nameof(Title), string.Empty);
    public static readonly StyledProperty<string> DescriptionProperty =
        AvaloniaProperty.Register<ToolCard, string>(nameof(Description), string.Empty);
    public static readonly StyledProperty<bool> IsAvailableProperty =
        AvaloniaProperty.Register<ToolCard, bool>(nameof(IsAvailable), true);

    public event EventHandler<RoutedEventArgs>? Clicked;

    public string IconSource { get => GetValue(IconSourceProperty); set => SetValue(IconSourceProperty, value); }
    public string IconSurface { get => GetValue(IconSurfaceProperty); set => SetValue(IconSurfaceProperty, value); }
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Description { get => GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }
    public bool IsAvailable { get => GetValue(IsAvailableProperty); set => SetValue(IsAvailableProperty, value); }

    public ToolCard()
    {
        InitializeComponent();
        DataContext = this;
        this.FindControl<Button>("CardButton")!.Click += (_, args) => Clicked?.Invoke(this, args);
    }
}

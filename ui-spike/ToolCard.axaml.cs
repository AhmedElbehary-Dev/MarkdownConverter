using Avalonia.Controls;
using Avalonia.Interactivity;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MarkdownConverter.UiSpike;

public partial class ToolCard : UserControl, INotifyPropertyChanged
{
    private string _iconSource = string.Empty;
    private string _iconSurface = "#29263C";
    private string _title = string.Empty;
    private string _description = string.Empty;
    private bool _isAvailable = true;
    private PropertyChangedEventHandler? _propertyChanged;

    public string IconSource { get => _iconSource; set => Set(ref _iconSource, value); }
    public string IconSurface { get => _iconSurface; set => Set(ref _iconSurface, value); }
    public string Title { get => _title; set => Set(ref _title, value); }
    public string Description { get => _description; set => Set(ref _description, value); }
    public bool IsAvailable { get => _isAvailable; set => Set(ref _isAvailable, value); }

    public event EventHandler<RoutedEventArgs>? Clicked;
    event PropertyChangedEventHandler? INotifyPropertyChanged.PropertyChanged
    {
        add => _propertyChanged += value;
        remove => _propertyChanged -= value;
    }

    public ToolCard()
    {
        InitializeComponent();
        DataContext = this;
        this.FindControl<Button>("CardButton")!.Click += (_, e) => Clicked?.Invoke(this, e);
    }

    private void InitializeComponent() => Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        _propertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

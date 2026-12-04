using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System.Collections.ObjectModel;
using Ursa.Controls;

namespace MarkdownConverter.UiSpike;

public partial class MainWindow : UrsaWindow
{
    private static readonly string[] PreviewStates =
    [
        "Empty",
        "Populated · demo",
        "Processing · simulated",
        "Success · simulated",
        "Error · simulated"
    ];

    private readonly ObservableCollection<DemoFile> _files = [];
    private string _previewState = PreviewStates[0];
    private bool _initializing = true;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        Find<ItemsControl>("FileList").ItemsSource = _files;
        Find<ComboBox>("PreviewStatePicker").ItemsSource = PreviewStates;
        Find<ComboBox>("PreviewStatePicker").SelectedIndex = 0;
        Find<ToolCard>("MarkdownCard").Clicked += (_, _) => ShowConverter(this, new RoutedEventArgs());
        _files.CollectionChanged += (_, _) => RefreshFiles();
        _initializing = false;
        SetPreviewState(PreviewStates[0], updatePicker: false);
    }

    private void InitializeComponent() => Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);

    private T Find<T>(string name) where T : Control => this.FindControl<T>(name)!;

    private void ShowOverview(object? sender, RoutedEventArgs e)
    {
        Find<Grid>("OverviewPage").IsVisible = true;
        Find<Grid>("ConverterPage").IsVisible = false;
        SetActiveNavigation("overview");
    }

    private void ShowConverter(object? sender, RoutedEventArgs e)
    {
        Find<Grid>("OverviewPage").IsVisible = false;
        Find<Grid>("ConverterPage").IsVisible = true;
        SetActiveNavigation("markdown");
    }

    private void Navigate_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: "overview" }) ShowOverview(sender, e);
        else if (sender is Button { Tag: "markdown" }) ShowConverter(sender, e);
    }

    private void SetActiveNavigation(string route)
    {
        foreach (var button in Find<StackPanel>("NavigationList").Children.OfType<Button>())
        {
            button.Classes.Remove("active");
            if (Equals(button.Tag, route)) button.Classes.Add("active");
        }
    }

    private void PreviewStateChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_initializing || Find<ComboBox>("PreviewStatePicker").SelectedItem is not string state) return;
        SetPreviewState(state, updatePicker: false);
    }

    private void SetPreviewState(string state, bool updatePicker = true)
    {
        _previewState = state;
        if (updatePicker && !Equals(Find<ComboBox>("PreviewStatePicker").SelectedItem, state))
        {
            _initializing = true;
            Find<ComboBox>("PreviewStatePicker").SelectedItem = state;
            _initializing = false;
        }

        _files.Clear();
        if (state != PreviewStates[0])
        {
            _files.Add(new DemoFile("product-brief.md", "18 KB · Demonstration file"));
            _files.Add(new DemoFile("release-checklist.md", "6 KB · Demonstration file"));
        }

        UpdateStatePresentation();
    }

    private void UpdateStatePresentation()
    {
        var (status, progress, label, note, color) = _previewState switch
        {
            "Processing · simulated" => ("Converting file 1 of 2", 42d, "42%", "SIMULATED OPERATION · No files are being converted.", "#A996FF"),
            "Success · simulated" => ("Conversion complete", 100d, "100%", "SIMULATED SUCCESS · Demonstration state only.", "#70D4AA"),
            "Error · simulated" => ("Conversion failed", 34d, "34%", "SIMULATED ERROR · Demonstration state only.", "#F08D98"),
            "Populated · demo" => ("Ready to convert", 0d, "—", "DEMO DATA · The conversion action is simulated.", "#A0A6B4"),
            _ => ("Add files to prepare a conversion.", 0d, "—", "DEMO WORKSPACE · No files are read or converted.", "#A0A6B4")
        };

        Find<TextBlock>("OperationStatusText").Text = status;
        Find<TextBlock>("OperationStatusText").Foreground = new SolidColorBrush(Color.Parse(color));
        Find<TextBlock>("OperationStateNote").Text = note;
        Find<TextBlock>("ProgressLabel").Text = label;
        Find<TextBlock>("ProgressLabel").Foreground = new SolidColorBrush(Color.Parse(color));
        Find<ProgressBar>("OperationProgress").Value = progress;
        Find<ProgressBar>("OperationProgress").Foreground = new SolidColorBrush(Color.Parse(color));
        Find<TextBlock>("FileCountText").Text = _files.Count.ToString();
        Find<Button>("ConvertButton").IsEnabled = _files.Count > 0 && _previewState != PreviewStates[2];
        Find<Button>("ConvertButton").Content = _previewState switch
        {
            "Processing · simulated" => "Processing…",
            "Success · simulated" => "Run again",
            "Error · simulated" => "Retry simulation",
            _ => "Simulate conversion"
        };
    }

    private void RefreshFiles()
    {
        Find<TextBlock>("FileCountText").Text = _files.Count.ToString();
        Find<StackPanel>("EmptyFilesPanel").IsVisible = _files.Count == 0;
        Find<ScrollViewer>("FileListScroll").IsVisible = _files.Count > 0;
        UpdateStatePresentation();
    }

    private void AddDemoFiles(object? sender, RoutedEventArgs e)
    {
        if (_files.Count == 0)
        {
            SetPreviewState(PreviewStates[1]);
            return;
        }
        if (_files.All(file => file.Name != "meeting-notes.md"))
            _files.Add(new DemoFile("meeting-notes.md", "11 KB · Demonstration file"));
        _previewState = PreviewStates[1];
        _initializing = true;
        Find<ComboBox>("PreviewStatePicker").SelectedItem = _previewState;
        _initializing = false;
        UpdateStatePresentation();
    }

    private void ClearDemoFiles(object? sender, RoutedEventArgs e) => SetPreviewState(PreviewStates[0]);

    private void ResetPreview(object? sender, RoutedEventArgs e) => SetPreviewState(PreviewStates[0]);

    private void RemoveDemoFile(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: DemoFile file }) _files.Remove(file);
        if (_files.Count == 0) SetPreviewState(PreviewStates[0]);
    }

    private void SimulateConversion(object? sender, RoutedEventArgs e) => SetPreviewState(PreviewStates[2]);
}

public sealed record DemoFile(string Name, string SizeLabel);

using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using MarkdownConverter.Converters;
using MarkdownConverter.Desktop.Services;
using MarkdownConverter.Desktop.Platform;
using MarkdownConverter.Desktop.UI;
using MarkdownConverter.Services;
using MarkdownConverter.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using Ursa.Controls;

namespace MarkdownConverter.Desktop;

public partial class MainWindow : UrsaWindow
{
    private readonly WorkspaceNavigationState _navigation = new();
    private readonly Dictionary<string, Control> _pages = new(StringComparer.Ordinal);
    private readonly Func<Func<Window?>, MainViewModel> _viewModelFactory;
    private bool _linuxDesktopIdentityApplied;

    public MainWindow()
        : this(getOwner => new MainViewModel(new ConversionService(), new AvaloniaUiPlatformServices(getOwner)))
    {
    }

    public MainWindow(Func<Func<Window?>, MainViewModel> viewModelFactory)
    {
        _viewModelFactory = viewModelFactory ?? throw new ArgumentNullException(nameof(viewModelFactory));
        InitializeComponent();
        AppVersionText.Text = GetVersionText();
        Opened += MainWindow_Opened;
        Closing += MainWindow_Closing;
        Closed += MainWindow_Closed;
        NavigateTo("overview");
    }

    internal bool IsShuttingDown { get; set; }

    private void Navigate_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string route })
        {
            NavigateTo(route);
        }
    }

    private void Back_Click(object? sender, RoutedEventArgs e)
    {
        if (_navigation.GoBack() && _navigation.CurrentRoute is { } route)
        {
            ShowRoute(route, _pages[GetPageKey(route)]);
        }
    }

    private void WorkspaceBreadcrumb_Click(object? sender, RoutedEventArgs e) => NavigateTo("overview");

    private async void About_Click(object? sender, RoutedEventArgs e)
    {
        await new AboutWindow().ShowDialog(this);
    }

    private void NavigateTo(string route)
    {
        if (!IsAvailableRoute(route))
        {
            return;
        }

        Control page;
        try
        {
            page = GetPage(route);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError($"Failed to create workspace route '{route}': {ex}");
            _ = new AvaloniaUiPlatformServices(() => this).ShowMessageAsync(
                "This page could not be opened. The current workspace is still available.", ToastKind.Error);
            return;
        }

        _navigation.Navigate(route);
        ShowRoute(route, page);
    }

    internal void NavigateFromTray(string route) => NavigateTo(route);

    private void ShowRoute(string route, Control page)
    {
        var title = GetRouteTitle(route);
        PageHost.Content = page;
        BreadcrumbCurrentText.Text = title;
        PageTitleText.Text = title;
        BackButton.IsEnabled = _navigation.CanGoBack;

        foreach (var button in NavigationList.GetVisualDescendants().OfType<Button>())
        {
            button.Classes.Remove("active");
            if (string.Equals(button.Tag as string, route, StringComparison.Ordinal))
            {
                button.Classes.Add("active");
            }
        }
    }

    private Control GetPage(string route)
    {
        var pageKey = GetPageKey(route);
        if (_pages.TryGetValue(pageKey, out var page))
        {
            return page;
        }

        page = pageKey switch
        {
            "overview" => new WorkspaceNoticeView("Workspace shell", "The Overview dashboard is planned for Phase 2. Your existing tools are available from the sidebar."),
            "markdown" => new MarkdownConverterView(_viewModelFactory(() => this)),
            "quickpaste" => new QuickPasteView(new QuickPasteViewModel(
                new ConversionService(), new AvaloniaUiPlatformServices(() => this), new QuickPasteStorageService())),
            "imagepdf" => new ImageToPdfView(),
            "compressor" => new PdfCompressorView(),
            "pdfeditor" => new PdfEditorView { NavigationRequested = NavigateTo },
            "settings" => new WorkspaceNoticeView("Settings", "Settings are not available in this version."),
            _ => new WorkspaceNoticeView("Unavailable", "This feature is not available in this version.")
        };

        _pages.Add(pageKey, page);
        return page;
    }

    private static string GetPageKey(string route) => route == "history" ? "quickpaste" : route;

    private static bool IsAvailableRoute(string route) => route is
        "overview" or "markdown" or "quickpaste" or "imagepdf" or "compressor" or "pdfeditor" or "history" or "settings";

    private static string GetRouteTitle(string route) => route switch
    {
        "overview" => "Overview",
        "markdown" => "Markdown Converter",
        "quickpaste" => "Quick Paste",
        "imagepdf" => "Image to PDF",
        "compressor" => "PDF Compressor",
        "pdfeditor" => "PDF Editor",
        "history" => "History",
        "settings" => "Settings",
        _ => "Workspace"
    };

    private static string GetVersionText()
    {
        var assembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
        var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrWhiteSpace(informational))
        {
            var metadata = informational.IndexOf('+');
            return "VERSION " + (metadata > 0 ? informational[..metadata] : informational);
        }

        return "VERSION " + (assembly.GetName().Version?.ToString(3) ?? "2.1.1");
    }

    private void MainWindow_Closing(object? sender, CancelEventArgs e)
    {
        if (!IsShuttingDown)
        {
            e.Cancel = true;
            Hide();
        }
    }

    private void MainWindow_Opened(object? sender, EventArgs e)
    {
        if (!_linuxDesktopIdentityApplied)
        {
            _linuxDesktopIdentityApplied = true;
            LinuxDesktopIntegration.TryApplyRuntimeIdentity(this);
        }

        if (Program.StartMinimized)
        {
            Hide();
        }

        var services = new AvaloniaUiPlatformServices(() => this);
        var updateService = new AutoUpdaterService(services);
        _ = System.Threading.Tasks.Task.Run(() => updateService.CheckForUpdatesBackgroundAsync());
    }

    private void MainWindow_Closed(object? sender, EventArgs e)
    {
        foreach (var disposable in _pages.Values.Distinct().OfType<IDisposable>())
        {
            disposable.Dispose();
        }
        _pages.Clear();
    }
}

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
using MarkdownConverter.Platform;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Ursa.Controls;

namespace MarkdownConverter.Desktop;

public partial class MainWindow : UrsaWindow
{
    private readonly WorkspaceNavigationState _navigation = new();
    private readonly Dictionary<string, Control> _pages = new(StringComparer.Ordinal);
    private readonly Func<Func<Window?>, MainViewModel> _viewModelFactory;
    private readonly OperationHistoryService _operationHistory;
    private readonly QuickPasteStorageService _quickPasteStorage;
    private AvaloniaUiPlatformServices _platformServices = null!;
    private bool _linuxDesktopIdentityApplied;
    private bool _exitNoticeOpen;

    public MainWindow()
    {
        _operationHistory = new OperationHistoryService();
        _quickPasteStorage = new QuickPasteStorageService();
        _viewModelFactory = getOwner => new MainViewModel(
            new ConversionService(), new AvaloniaUiPlatformServices(getOwner), _operationHistory);
        InitializeWindow();
    }

    public MainWindow(Func<Func<Window?>, MainViewModel> viewModelFactory)
    {
        _viewModelFactory = viewModelFactory ?? throw new ArgumentNullException(nameof(viewModelFactory));
        _operationHistory = new OperationHistoryService();
        _quickPasteStorage = new QuickPasteStorageService();
        InitializeWindow();
    }

    private void InitializeWindow()
    {
        InitializeComponent();
        _platformServices = new AvaloniaUiPlatformServices(() => this);
        AppVersionText.Text = GetVersionText();
        Opened += MainWindow_Opened;
        Closing += MainWindow_Closing;
        Closed += MainWindow_Closed;
        NavigateTo("overview");
    }

    internal bool IsShuttingDown { get; set; }

    internal async Task<bool> RequestExplicitExitAsync()
    {
        var operations = _pages.Values
            .OfType<ContentControl>()
            .Select(page => page.DataContext)
            .OfType<IActiveOperationState>();

        if (ActiveOperationGuard.CanExit(operations))
        {
            return true;
        }

        if (_exitNoticeOpen)
        {
            return false;
        }

        // The warning is modal and owned by this window. Restore the owner first
        // so Exit from the tray cannot leave the warning hidden behind its owner.
        Show();
        WindowState = WindowState.Normal;
        Activate();

        _exitNoticeOpen = true;
        try
        {
            await _platformServices.ShowMessageAsync(
                "A file operation is still running. Let it finish, then choose Exit again. You can close this window to keep the app running in the tray.",
                ToastKind.Neutral);
        }
        finally
        {
            _exitNoticeOpen = false;
        }

        return false;
    }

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
            _ = _platformServices.ShowMessageAsync(
                "This page could not be opened. The current workspace is still available.", ToastKind.Error);
            return;
        }

        _navigation.Navigate(route);
        ShowRoute(route, page);
    }

    internal void NavigateFromTray(string route) => NavigateTo(route);

    private void ShowRoute(string route, Control page)
    {
        if (page is HistoryView { ViewModel: { } historyViewModel })
        {
            _ = historyViewModel.RefreshAsync();
        }

        var title = GetRouteTitle(route);
        PageHost.Content = page;
        var isOverview = route == "overview";
        BreadcrumbCurrentText.Text = title;
        PageTitleText.Text = title;
        BackButton.IsVisible = !isOverview;
        PageHeaderText.IsVisible = !isOverview;
        PageHeaderGrid.MinHeight = isOverview ? 36 : 52;
        PageHeaderGrid.Margin = isOverview ? new Avalonia.Thickness(0, 0, 0, 8) : new Avalonia.Thickness(0, 0, 0, 14);
        ProcessingInfo.IsVisible = !isOverview;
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
            "overview" => new OverviewDashboardView(NavigateTo),
            "markdown" => new MarkdownConverterView(_viewModelFactory(() => this)),
            "quickpaste" => new QuickPasteView(new QuickPasteViewModel(
                new ConversionService(), _platformServices, _quickPasteStorage, _operationHistory)),
            "history" => new HistoryView(new HistoryViewModel(
                _operationHistory, _quickPasteStorage, _platformServices, LoadQuickPasteNoteAsync)),
            "imagepdf" => new ImageToPdfView(() => this, _operationHistory),
            "compressor" => new PdfCompressorView(() => this, _operationHistory),
            "pdfeditor" => new PdfEditorView(() => this, _operationHistory) { NavigationRequested = NavigateTo },
            "settings" => new SettingsView(),
            _ => new WorkspaceNoticeView("Unavailable", "This feature is not available in this version.")
        };

        _pages.Add(pageKey, page);
        return page;
    }

    private static string GetPageKey(string route) => route;

    private async Task LoadQuickPasteNoteAsync(string id)
    {
        NavigateTo("quickpaste");
        if (GetPage("quickpaste") is QuickPasteView { DataContext: QuickPasteViewModel viewModel } view)
        {
            await viewModel.Initialization.ConfigureAwait(true);
            await viewModel.LoadEntryByIdAsync(id).ConfigureAwait(true);
        }
    }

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

        var updateService = new AutoUpdaterService(_platformServices);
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

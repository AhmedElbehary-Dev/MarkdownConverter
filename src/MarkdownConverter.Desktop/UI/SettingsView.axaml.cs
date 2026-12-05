using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using MarkdownConverter.Desktop.Platform;

namespace MarkdownConverter.Desktop.UI;

public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();
        var supported = OperatingSystem.IsWindows();
        StartWithWindowsToggle.IsEnabled = supported;
        StartWithWindowsToggle.IsChecked = supported && WindowsStartupManager.IsStartWithWindows();
        AvailabilityText.Text = supported
            ? "This preference uses the current-user startup registration already supported by the app."
            : "Sign-in startup is currently available on Windows only.";
        StatusText.Text = string.Empty;
        StartWithWindowsToggle.PropertyChanged += StartWithWindowsToggle_Changed;
    }

    private void StartWithWindowsToggle_Changed(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != ToggleButton.IsCheckedProperty || !OperatingSystem.IsWindows())
            return;

        try
        {
            WindowsStartupManager.SetStartWithWindows(StartWithWindowsToggle.IsChecked == true);
            StatusText.Text = StartWithWindowsToggle.IsChecked == true
                ? $"{BrandIdentity.DisplayName} will start minimized after you sign in."
                : $"{BrandIdentity.DisplayName} will no longer start automatically.";
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            StartWithWindowsToggle.IsChecked = OperatingSystem.IsWindows() && WindowsStartupManager.IsStartWithWindows();
            StatusText.Text = $"Could not update the startup preference: {ex.Message}";
        }
    }
}

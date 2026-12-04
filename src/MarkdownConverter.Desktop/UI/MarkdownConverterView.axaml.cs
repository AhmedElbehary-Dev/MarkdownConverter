using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using MarkdownConverter.Converters;
using MarkdownConverter.Desktop.Services;
using MarkdownConverter.Desktop.Platform;
using MarkdownConverter.ViewModels;
using Avalonia.Platform.Storage;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace MarkdownConverter.Desktop.UI;

public partial class MarkdownConverterView : UserControl, IDisposable
{
    private static readonly IBrush DropZoneIdleBackground = Brush.Parse("#242B36");
    private static readonly IBrush DropZoneActiveBackground = Brush.Parse("#2B3940");
    private static readonly IBrush DropZoneIdleBorder = Brush.Parse("#4B5565");
    private static readonly IBrush DropZoneActiveBorder = Brush.Parse("#917EFF");

    public MarkdownConverterView()
    {
        InitializeComponent();
        ApplyDropZoneVisualState(isActive: false);
        if (this.FindControl<Border>("DropZone") is { } dropZone)
        {
            DragDrop.SetAllowDrop(dropZone, true);
        }
    }

    public MarkdownConverterView(MainViewModel viewModel) : this()
    {
        DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
    }

    private MainViewModel? ViewModel => DataContext as MainViewModel;

    private void DropZone_Tapped(object? sender, TappedEventArgs e)
    {
        if (ViewModel is not { IsBusy: false } viewModel)
        {
            return;
        }

        if (e.Source is Button)
        {
            return;
        }

        if (viewModel.BrowseCommand.CanExecute(null))
        {
            viewModel.BrowseCommand.Execute(null);
        }

        e.Handled = true;
    }

    private void DropZone_DragOver(object? sender, DragEventArgs e)
    {
        if (ViewModel is not { IsBusy: false } viewModel)
        {
            e.DragEffects = DragDropEffects.None;
            e.Handled = true;
            return;
        }

        e.DragEffects = GetDragDropEffects(e);
        viewModel.IsDropZoneActive = e.DragEffects == DragDropEffects.Copy;
        ApplyDropZoneVisualState(viewModel.IsDropZoneActive);
        e.Handled = true;
    }

    private void DropZone_DragLeave(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is MainViewModel viewModel)
        {
            viewModel.IsDropZoneActive = false;
        }

        ApplyDropZoneVisualState(isActive: false);
    }

    private void DropZone_Drop(object? sender, DragEventArgs e)
    {
        if (ViewModel is not { IsBusy: false } viewModel)
        {
            e.Handled = true;
            return;
        }

        if (TryGetDroppedFiles(e, out var filePaths) && filePaths.Length > 0)
        {
            viewModel.TrySetSelectedMarkdownPathsFromDrop(filePaths);
        }

        viewModel.IsDropZoneActive = false;
        ApplyDropZoneVisualState(isActive: false);
        e.Handled = true;
    }

    private static DragDropEffects GetDragDropEffects(DragEventArgs e)
    {
        // Use Avalonia 11's recommended API to check for file data.
        // e.Data.GetFiles() returns non-null when files are being dragged,
        // even during DragOver when actual paths may not be accessible yet.
        if (e.Data.GetFiles() != null)
        {
            return DragDropEffects.Copy;
        }

        // Fallback: check via Contains for legacy format strings
        if (e.Data.Contains(DataFormats.Files)
            || e.Data.Contains("FileNames")
            || e.Data.Contains("FileName"))
        {
            return DragDropEffects.Copy;
        }

        return DragDropEffects.None;
    }

    private static bool TryGetDroppedFiles(DragEventArgs e, out string[] filePaths)
    {
        filePaths = Array.Empty<string>();

        // 1. Try Avalonia 11 Storage Items (Recommended)
        var storageItems = e.Data.GetFiles();
        if (storageItems != null)
        {
            var paths = storageItems.Select(GetLocalPath).Where(p => !string.IsNullOrWhiteSpace(p)).Cast<string>().ToArray();
            if (paths.Length > 0)
            {
                filePaths = paths;
                return true;
            }
        }

        // 2. Try Legacy File Paths list (Strings)
        var legacyFiles = e.Data.Get(DataFormats.Files);
        if (legacyFiles is IEnumerable<string> stringPaths)
        {
            var validPaths = stringPaths.Where(p => !string.IsNullOrWhiteSpace(p)).ToArray();
            if (validPaths.Length > 0)
            {
                filePaths = validPaths;
                return true;
            }
        }
        else if (legacyFiles is IEnumerable<object> objectPaths)
        {
            var validPaths = objectPaths.Select(o => o?.ToString()).Where(p => !string.IsNullOrWhiteSpace(p)).Cast<string>().ToArray();
            if (validPaths.Length > 0)
            {
                filePaths = validPaths;
                return true;
            }
        }

        // 3. Last ditch effort: Platform-specific keys
        if (e.Data.Get("FileNames") is IEnumerable<string> fileNames)
        {
            var validNames = fileNames.Where(p => !string.IsNullOrWhiteSpace(p)).ToArray();
            if (validNames.Length > 0)
            {
                filePaths = validNames;
                return true;
            }
        }

        return false;
    }

    private void ApplyDropZoneVisualState(bool isActive)
    {
        if (this.FindControl<Border>("DropZone") is not { } border)
        {
            return;
        }

        border.Background = isActive ? DropZoneActiveBackground : DropZoneIdleBackground;
        border.BorderBrush = isActive ? DropZoneActiveBorder : DropZoneIdleBorder;
    }

    private static string? GetLocalPath(IStorageItem? item)
    {
        if (item == null) return null;

        // TryGetLocalPath is the most reliable way in Avalonia 11 to get a filesystem path
        var localPath = item.TryGetLocalPath();
        if (!string.IsNullOrWhiteSpace(localPath))
        {
            return localPath;
        }

        // Fallback to Uri parsing if extension method returns null
        if (item.Path is { IsFile: true } uri)
        {
            return uri.LocalPath;
        }

        return null;
    }

    public void Dispose()
    {
        (DataContext as IDisposable)?.Dispose();
    }

}


using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MarkdownConverter.Models;
using MarkdownConverter.Platform;
using MarkdownConverter.Services;

namespace MarkdownConverter.ViewModels;

public sealed class HistoryViewModel : ViewModelBase, IActiveOperationState
{
    private readonly OperationHistoryService _operationHistory;
    private readonly QuickPasteStorageService _quickPasteStorage;
    private readonly IUiPlatformServices _platform;
    private readonly Func<string, Task> _loadQuickPasteNote;
    private string _searchQuery = string.Empty;
    private string _selectedTool = "All tools";
    private bool _showSavedNotes;
    private bool _isBusy;
    private string _statusText = string.Empty;

    public HistoryViewModel(
        OperationHistoryService operationHistory,
        QuickPasteStorageService quickPasteStorage,
        IUiPlatformServices platform,
        Func<string, Task> loadQuickPasteNote)
    {
        _operationHistory = operationHistory ?? throw new ArgumentNullException(nameof(operationHistory));
        _quickPasteStorage = quickPasteStorage ?? throw new ArgumentNullException(nameof(quickPasteStorage));
        _platform = platform ?? throw new ArgumentNullException(nameof(platform));
        _loadQuickPasteNote = loadQuickPasteNote ?? throw new ArgumentNullException(nameof(loadQuickPasteNote));

        ToolFilters = new ObservableCollection<string>
        {
            "All tools", "Markdown Converter", "Quick Paste", "Image to PDF", "PDF Compressor", "PDF Editor"
        };
        Activity = new ObservableCollection<OperationHistoryRecord>();
        SavedNotes = new ObservableCollection<QuickPasteEntry>();
        ShowActivityCommand = new RelayCommand(_ => ShowSavedNotes = false);
        ShowSavedNotesCommand = new RelayCommand(_ => ShowSavedNotes = true);
        OpenActivityCommand = new AsyncRelayCommand<OperationHistoryRecord>(OpenActivityAsync, _ => !IsBusy);
        OpenFolderCommand = new RelayCommand(OpenFolder, _ => !IsBusy);
        RemoveActivityCommand = new AsyncRelayCommand<OperationHistoryRecord>(RemoveActivityAsync, _ => !IsBusy);
        LoadNoteCommand = new AsyncRelayCommand<QuickPasteEntry>(LoadNoteAsync, entry => !IsBusy && entry?.FileExists == true);
        DeleteNoteCommand = new AsyncRelayCommand<QuickPasteEntry>(DeleteNoteAsync, _ => !IsBusy);
        RefreshCommand = new AsyncRelayCommand(RefreshAsync, () => !IsBusy);
        Initialization = RefreshAsync();
    }

    public Task Initialization { get; }
    public ObservableCollection<OperationHistoryRecord> Activity { get; }
    public ObservableCollection<QuickPasteEntry> SavedNotes { get; }
    public ObservableCollection<string> ToolFilters { get; }
    public bool IsOperationActive => IsBusy;

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                RefreshCommand.RaiseCanExecuteChanged();
                OpenActivityCommand.RaiseCanExecuteChanged();
                RemoveActivityCommand.RaiseCanExecuteChanged();
                LoadNoteCommand.RaiseCanExecuteChanged();
                DeleteNoteCommand.RaiseCanExecuteChanged();
                OpenFolderCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            if (SetProperty(ref _searchQuery, value))
                ApplyFilters();
        }
    }

    public string SelectedTool
    {
        get => _selectedTool;
        set
        {
            if (SetProperty(ref _selectedTool, value))
                ApplyFilters();
        }
    }

    public bool ShowSavedNotes
    {
        get => _showSavedNotes;
        private set
        {
            if (SetProperty(ref _showSavedNotes, value))
                OnPropertyChanged(nameof(ShowActivity));
        }
    }

    public bool ShowActivity => !ShowSavedNotes;

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public string ActivityEmptyText => Activity.Count == 0 && !IsBusy
        ? "No activity matches this search."
        : string.Empty;
    public string NotesEmptyText => SavedNotes.Count == 0 && !IsBusy
        ? "No saved notes match this search."
        : string.Empty;

    public RelayCommand ShowActivityCommand { get; }
    public RelayCommand ShowSavedNotesCommand { get; }
    public AsyncRelayCommand<OperationHistoryRecord> OpenActivityCommand { get; }
    public RelayCommand OpenFolderCommand { get; }
    public AsyncRelayCommand<OperationHistoryRecord> RemoveActivityCommand { get; }
    public AsyncRelayCommand<QuickPasteEntry> LoadNoteCommand { get; }
    public AsyncRelayCommand<QuickPasteEntry> DeleteNoteCommand { get; }
    public AsyncRelayCommand RefreshCommand { get; }

    public async Task RefreshAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            var recordsTask = _operationHistory.LoadAsync();
            var notesTask = _quickPasteStorage.LoadHistoryAsync();
            await Task.WhenAll(recordsTask, notesTask).ConfigureAwait(true);
            _allRecords = recordsTask.Result.ToList();
            _allNotes = notesTask.Result;
            ApplyFilters();
            StatusText = string.Empty;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            StatusText = "History could not be loaded: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(ActivityEmptyText));
            OnPropertyChanged(nameof(NotesEmptyText));
        }
    }

    private System.Collections.Generic.List<OperationHistoryRecord> _allRecords = new();
    private System.Collections.Generic.List<QuickPasteEntry> _allNotes = new();

    private void ApplyFilters()
    {
        var query = SearchQuery.Trim();
        var records = _allRecords
            .Where(record => SelectedTool == "All tools" || record.Tool == SelectedTool)
            .Where(record => query.Length == 0
                || record.Tool.Contains(query, StringComparison.OrdinalIgnoreCase)
                || record.Action.Contains(query, StringComparison.OrdinalIgnoreCase)
                || record.FileNames.Any(file => file.Contains(query, StringComparison.OrdinalIgnoreCase))
                || (record.OutputPath?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false))
            .OrderByDescending(record => record.CompletedAtUtc)
            .ToArray();
        Activity.Clear();
        foreach (var record in records) Activity.Add(record);

        var notes = _allNotes
            .Where(note => SelectedTool is "All tools" or "Quick Paste")
            .Where(note => query.Length == 0
                || note.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                || note.FileName.Contains(query, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(note => note.CreatedAt)
            .ToArray();
        SavedNotes.Clear();
        foreach (var note in notes) SavedNotes.Add(note);
        OnPropertyChanged(nameof(ActivityEmptyText));
        OnPropertyChanged(nameof(NotesEmptyText));
    }

    public async Task OpenActivityAsync(OperationHistoryRecord? record)
    {
        if (record is null || IsBusy) return;
        if (!string.IsNullOrWhiteSpace(record.QuickPasteEntryId))
        {
            await _loadQuickPasteNote(record.QuickPasteEntryId).ConfigureAwait(true);
            return;
        }
        if (string.IsNullOrWhiteSpace(record.OutputPath) || !File.Exists(record.OutputPath))
        {
            StatusText = "The output file is missing. Its activity record can still be removed.";
            return;
        }
        try
        {
            _platform.OpenPathWithShell(record.OutputPath);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            StatusText = "Could not open output: " + ex.Message;
        }
    }

    public void OpenFolder(object? parameter)
    {
        if (parameter is not OperationHistoryRecord { OutputPath: { } path }) return;
        var folder = Directory.Exists(path) ? path : Path.GetDirectoryName(path);
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            StatusText = "The output folder is missing.";
            return;
        }
        try { _platform.OpenPathWithShell(folder); }
        catch (Exception ex) when (ex is not OperationCanceledException) { StatusText = "Could not open folder: " + ex.Message; }
    }

    public async Task RemoveActivityAsync(OperationHistoryRecord? record)
    {
        if (record is null || IsBusy) return;
        IsBusy = true;
        try
        {
            await _operationHistory.RemoveAsync(record.OperationId).ConfigureAwait(true);
            _allRecords.RemoveAll(candidate => candidate.OperationId == record.OperationId);
            ApplyFilters();
            StatusText = "Activity removed. Output files were not deleted.";
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            StatusText = "Could not remove activity: " + ex.Message;
        }
        finally { IsBusy = false; }
    }

    public async Task LoadNoteAsync(QuickPasteEntry? note)
    {
        if (note is null || IsBusy) return;
        await _loadQuickPasteNote(note.Id).ConfigureAwait(true);
    }

    private async Task DeleteNoteAsync(QuickPasteEntry? note)
    {
        if (note is null || IsBusy) return;
        IsBusy = true;
        try
        {
            if (!await _platform.ShowConfirmAsync(
                "Delete saved note?",
                $"Delete '{note.Title}' and its saved Quick Paste file? This does not delete exported files."))
                return;
            await _quickPasteStorage.DeleteAsync(note.Id).ConfigureAwait(true);
            _allNotes.RemoveAll(candidate => candidate.Id == note.Id);
            ApplyFilters();
            StatusText = "Saved note deleted. Exported files were not deleted.";
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            StatusText = "Could not delete saved note: " + ex.Message;
        }
        finally { IsBusy = false; }
    }
}

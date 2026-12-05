using MarkdownConverter.Converters;
using MarkdownConverter.Models;
using MarkdownConverter.Platform;
using MarkdownConverter.Services;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Collections.Generic;

namespace MarkdownConverter.ViewModels
{
    public class QuickPasteViewModel : ViewModelBase, IDisposable, IActiveOperationState
    {
        private readonly IUiPlatformServices _uiPlatformServices;
        private readonly ConversionService _conversionService;
        private readonly QuickPasteStorageService _storageService;
        private readonly OperationHistoryService? _operationHistory;
        private readonly IUiTimer _toastTimer;

        private string _title = string.Empty;
        private string _markdownContent = string.Empty;
        private OutputFormat _selectedFormat;
        private QuickPasteEntry? _selectedHistoryEntry;
        private string? _loadedEntryId;
        private string _searchQuery = string.Empty;
        private bool _isBusy;
        private bool _isHistoryLoading;
        private string _statusText = "Ready";
        private StatusKind _statusKind = StatusKind.Neutral;
        private bool _isToastVisible;
        private string _toastMessage = string.Empty;
        private ToastKind _toastKind = ToastKind.Success;

        private List<QuickPasteEntry> _allHistory = new();

        public QuickPasteViewModel(
            ConversionService conversionService, 
            IUiPlatformServices uiPlatformServices,
            QuickPasteStorageService storageService,
            OperationHistoryService? operationHistory = null)
        {
            _conversionService = conversionService ?? throw new ArgumentNullException(nameof(conversionService));
            _uiPlatformServices = uiPlatformServices ?? throw new ArgumentNullException(nameof(uiPlatformServices));
            _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
            _operationHistory = operationHistory;

            Formats = new ObservableCollection<FormatOption>
            {
                new FormatOption("PDF", OutputFormat.Pdf, "pdf"),
                new FormatOption("Word", OutputFormat.Word, "docx"),
                new FormatOption("Excel", OutputFormat.Excel, "xlsx")
            };
            SelectedFormat = Formats.First().Value;

            SaveCommand = new AsyncRelayCommand(async () => { await SaveAsync().ConfigureAwait(true); }, () => !IsBusy && !IsHistoryLoading && !string.IsNullOrWhiteSpace(MarkdownContent));
            SaveAndExportCommand = new AsyncRelayCommand(SaveAndExportAsync, () => !IsBusy && !IsHistoryLoading && !string.IsNullOrWhiteSpace(MarkdownContent));
            LoadEntryCommand = new AsyncRelayCommand<QuickPasteEntry>(LoadEntryAsync, _ => !IsBusy && !IsHistoryLoading);
            DeleteEntryCommand = new AsyncRelayCommand<QuickPasteEntry>(DeleteEntryAsync, _ => !IsBusy && !IsHistoryLoading);
            ClearEditorCommand = new RelayCommand(_ => ClearEditor(), _ => !IsBusy);
            PasteFromClipboardCommand = new AsyncRelayCommand(PasteFromClipboardAsync, () => !IsBusy);
            SearchCommand = new RelayCommand(_ => FilterHistory(), _ => true);

            _toastTimer = _uiPlatformServices.CreateTimer(TimeSpan.FromSeconds(3), OnToastTimerTick);

            Initialization = InitializeAsync();
        }

        public Task Initialization { get; }

        private async Task InitializeAsync()
        {
            IsHistoryLoading = true;
            StatusText = "Loading history...";
            try
            {
                await LoadHistoryAsync();
                await CheckClipboardForAutoFillAsync();
                StatusText = "Ready";
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                StatusText = "History could not be loaded. Existing saved data was left unchanged.";
                StatusKind = StatusKind.Error;
                ShowToast("Failed to load history: " + ex.Message, ViewModels.ToastKind.Error);
            }
            finally
            {
                IsHistoryLoading = false;
            }
        }

        public void Dispose()
        {
            _toastTimer.Dispose();
        }

        public string Title
        {
            get => _title;
            set
            {
                if (SetProperty(ref _title, value))
                    OnPropertyChanged(nameof(EditorDocumentStatus));
            }
        }

        public string EditorDocumentStatus => LoadedEntryId is null
            ? "New document — saving creates a separate note."
            : $"Editing saved note: {Title}";

        public string MarkdownContent
        {
            get => _markdownContent;
            set
            {
                if (SetProperty(ref _markdownContent, value))
                {
                    if (LoadedEntryId is null && string.IsNullOrWhiteSpace(Title))
                    {
                        Title = _storageService.ExtractTitle(value);
                    }
                    RaiseCommandStates();
                }
            }
        }

        public ObservableCollection<FormatOption> Formats { get; }

        public OutputFormat SelectedFormat
        {
            get => _selectedFormat;
            set => SetProperty(ref _selectedFormat, value);
        }

        public ObservableCollection<QuickPasteEntry> History { get; } = new();

        public bool IsHistoryLoading
        {
            get => _isHistoryLoading;
            private set
            {
                if (SetProperty(ref _isHistoryLoading, value))
                {
                    OnPropertyChanged(nameof(IsHistoryEmpty));
                    RaiseCommandStates();
                }
            }
        }

        public bool IsHistoryEmpty => !IsHistoryLoading && History.Count == 0;

        public bool HasHistory => History.Count > 0;

        public string EmptyHistoryText => _allHistory.Count == 0
            ? "No notes saved yet."
            : "No notes match your search.";

        public QuickPasteEntry? SelectedHistoryEntry
        {
            get => _selectedHistoryEntry;
            set => SetProperty(ref _selectedHistoryEntry, value);
        }

        public string? LoadedEntryId
        {
            get => _loadedEntryId;
            private set
            {
                if (SetProperty(ref _loadedEntryId, value))
                {
                    OnPropertyChanged(nameof(EditorDocumentStatus));
                    RaiseCommandStates();
                }
            }
        }

        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                if (SetProperty(ref _searchQuery, value))
                {
                    FilterHistory();
                    OnPropertyChanged(nameof(EmptyHistoryText));
                }
            }
        }

        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    RaiseCommandStates();
                }
            }
        }

        public bool IsOperationActive => IsBusy;

        public string StatusText
        {
            get => _statusText;
            private set => SetProperty(ref _statusText, value);
        }

        public StatusKind StatusKind
        {
            get => _statusKind;
            private set => SetProperty(ref _statusKind, value);
        }

        public bool IsToastVisible
        {
            get => _isToastVisible;
            private set => SetProperty(ref _isToastVisible, value);
        }

        public string ToastMessage
        {
            get => _toastMessage;
            private set => SetProperty(ref _toastMessage, value);
        }

        public ToastKind ToastKind
        {
            get => _toastKind;
            private set => SetProperty(ref _toastKind, value);
        }

        public AsyncRelayCommand SaveCommand { get; }
        public AsyncRelayCommand SaveAndExportCommand { get; }
        public AsyncRelayCommand<QuickPasteEntry> LoadEntryCommand { get; }
        public AsyncRelayCommand<QuickPasteEntry> DeleteEntryCommand { get; }
        public RelayCommand ClearEditorCommand { get; }
        public AsyncRelayCommand PasteFromClipboardCommand { get; }
        public RelayCommand SearchCommand { get; }

        private async Task LoadHistoryAsync()
        {
            var history = await _storageService.LoadHistoryAsync();
            _allHistory = history;
            FilterHistory();
        }

        private void FilterHistory()
        {
            History.Clear();
            var query = SearchQuery?.ToLowerInvariant() ?? "";
            var filtered = string.IsNullOrWhiteSpace(query)
                ? _allHistory
                : _allHistory.Where(e => e.Title.ToLowerInvariant().Contains(query) || e.FileName.ToLowerInvariant().Contains(query));

            foreach (var item in filtered)
            {
                History.Add(item);
            }
            OnPropertyChanged(nameof(IsHistoryEmpty));
            OnPropertyChanged(nameof(HasHistory));
            OnPropertyChanged(nameof(EmptyHistoryText));
        }

        private async Task CheckClipboardForAutoFillAsync()
        {
            try
            {
                var text = await _uiPlatformServices.GetClipboardTextAsync();
                if (!string.IsNullOrWhiteSpace(text) && IsMarkdownLikely(text) && string.IsNullOrWhiteSpace(MarkdownContent))
                {
                    MarkdownContent = text;
                    ShowToast("Auto-filled from clipboard", ViewModels.ToastKind.Success);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException) { /* Ignore clipboard errors on load */ }
        }

        private bool IsMarkdownLikely(string text)
        {
            return text.Contains("# ") || text.Contains("```") || text.Contains("**") || text.Contains("- ") || text.Contains("* ");
        }

        public async Task<bool> SaveAsync()
        {
            if (IsBusy || IsHistoryLoading || string.IsNullOrWhiteSpace(MarkdownContent)) return false;

            IsBusy = true;
            StatusText = "Saving...";
            
            try
            {
                var finalTitle = string.IsNullOrWhiteSpace(Title) ? _storageService.ExtractTitle(MarkdownContent) : Title;
                
                QuickPasteEntry savedEntry;
                if (LoadedEntryId is { } loadedEntryId)
                {
                    await _storageService.UpdateAsync(loadedEntryId, finalTitle, MarkdownContent);
                    Title = finalTitle;
                    savedEntry = (await _storageService.LoadHistoryAsync()).First(entry => entry.Id == loadedEntryId);
                    await RecordOperationAsync("Update", savedEntry);
                    ShowToast("Updated successfully", ViewModels.ToastKind.Success);
                }
                else
                {
                    savedEntry = await _storageService.SaveAsync(finalTitle, MarkdownContent);
                    LoadedEntryId = savedEntry.Id;
                    SelectedHistoryEntry = savedEntry;
                    Title = savedEntry.Title;
                    await RecordOperationAsync("Save", savedEntry);
                    ShowToast("Saved to history", ViewModels.ToastKind.Success);
                }
                
                await LoadHistoryAsync();
                SelectedHistoryEntry = _allHistory.FirstOrDefault(entry => entry.Id == LoadedEntryId);
                StatusText = "Saved";
                StatusKind = StatusKind.Success;
                return true;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                StatusText = "Save failed";
                StatusKind = StatusKind.Error;
                ShowToast("Failed to save: " + ex.Message, ViewModels.ToastKind.Error);
                return false;
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task SaveAndExportAsync()
        {
            if (!await SaveAsync().ConfigureAwait(true) || LoadedEntryId is not { } loadedEntryId)
                return;

            var note = _allHistory.FirstOrDefault(entry => entry.Id == loadedEntryId);
            if (note is null) return;
            var markdownSnapshot = MarkdownContent;
            var noteTitle = Title;
            IsBusy = true;
            string? tempMd = null;

            try
            {
                var outputFolder = await _uiPlatformServices.PickOutputFolderAsync(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
                if (string.IsNullOrWhiteSpace(outputFolder)) return;

                StatusText = "Converting...";
                StatusKind = StatusKind.Info;
                var ext = Formats.FirstOrDefault(f => f.Value == SelectedFormat)?.Extension ?? "pdf";
                var outputPath = GetUniqueOutputPath(outputFolder, noteTitle, ext);

                // Write temp markdown file for ConversionService
                tempMd = Path.Combine(Path.GetTempPath(), "Nuvokitra-QuickPaste-" + Guid.NewGuid().ToString("N") + ".md");
                await File.WriteAllTextAsync(tempMd, markdownSnapshot);

                await _conversionService.ConvertAsync(tempMd, outputPath, ext);

                await RecordHistorySafelyAsync("Export " + ext.ToUpperInvariant(), [note.FileName], outputPath, loadedEntryId);
                try
                {
                    await _storageService.MarkExportedAsync(loadedEntryId, ext);
                    await LoadHistoryAsync();
                }
                catch (Exception metadataError) when (metadataError is not OperationCanceledException)
                {
                    ShowToast("Export succeeded, but saved-note metadata could not be refreshed: " + metadataError.Message,
                        ViewModels.ToastKind.Error);
                }

                StatusText = "Converted successfully";
                StatusKind = StatusKind.Success;
                await _uiPlatformServices.ShowMessageAsync("Export successful! Saved to:" + Environment.NewLine + outputPath, ViewModels.ToastKind.Success);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                StatusText = "Export failed";
                StatusKind = StatusKind.Error;
                ShowToast("Failed to export: " + ex.Message, ViewModels.ToastKind.Error);
                await _uiPlatformServices.ShowMessageAsync("Export failed:" + Environment.NewLine + ex.Message, ViewModels.ToastKind.Error);
            }
            finally
            {
                if (tempMd is not null)
                {
                    try { if (File.Exists(tempMd)) File.Delete(tempMd); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
                IsBusy = false;
            }
        }

        private async Task LoadEntryAsync(QuickPasteEntry? entry)
        {
            if (entry == null || IsBusy || IsHistoryLoading) return;
            IsBusy = true;
            try
            {
                var content = await _storageService.LoadContentAsync(entry.Id);
                if (content != null)
                {
                    SelectedHistoryEntry = entry;
                    LoadedEntryId = entry.Id;
                    _markdownContent = content; // bypass property setter so it doesn't auto-extract title
                    OnPropertyChanged(nameof(MarkdownContent));
                    Title = entry.Title;
                    StatusText = "Loaded";
                    RaiseCommandStates();
                }
                else
                {
                    StatusText = "This saved note is missing. Remove its stale history entry or restore the file.";
                    StatusKind = StatusKind.Error;
                    ShowToast("Saved note file not found", ViewModels.ToastKind.Error);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                StatusText = "Load failed";
                StatusKind = StatusKind.Error;
                ShowToast("Failed to load note: " + ex.Message, ViewModels.ToastKind.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task DeleteEntryAsync(QuickPasteEntry? entry)
        {
            if (entry == null || IsBusy || IsHistoryLoading) return;
            IsBusy = true;
            try
            {
                if (!await _uiPlatformServices.ShowConfirmAsync(
                    "Delete saved note?",
                    $"Delete '{entry.Title}' from Quick Paste? This removes the saved note file and its history entry."))
                    return;

                await _storageService.DeleteAsync(entry.Id);
                await LoadHistoryAsync();
                if (LoadedEntryId == entry.Id)
                    ClearEditor();
                else if (SelectedHistoryEntry?.Id == entry.Id)
                    SelectedHistoryEntry = null;
                ShowToast("Deleted saved note", ViewModels.ToastKind.Success);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                StatusText = "Delete failed";
                StatusKind = StatusKind.Error;
                ShowToast("Failed to delete note: " + ex.Message, ViewModels.ToastKind.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ClearEditor()
        {
            SelectedHistoryEntry = null;
            LoadedEntryId = null;
            MarkdownContent = string.Empty;
            Title = string.Empty;
            StatusText = "Ready";
            StatusKind = StatusKind.Neutral;
        }

        private async Task PasteFromClipboardAsync()
        {
            var text = await _uiPlatformServices.GetClipboardTextAsync();
            if (!string.IsNullOrWhiteSpace(text))
            {
                MarkdownContent = text;
                ShowToast("Pasted from clipboard", ViewModels.ToastKind.Success);
            }
        }

        private void ShowToast(string message, ToastKind kind)
        {
            ToastMessage = message;
            ToastKind = kind;
            IsToastVisible = true;
            _toastTimer.Stop();
            _toastTimer.Start();
        }

        private void OnToastTimerTick()
        {
            IsToastVisible = false;
            _toastTimer.Stop();
        }

        private void RaiseCommandStates()
        {
            SaveCommand.RaiseCanExecuteChanged();
            SaveAndExportCommand.RaiseCanExecuteChanged();
            LoadEntryCommand.RaiseCanExecuteChanged();
            DeleteEntryCommand.RaiseCanExecuteChanged();
            ClearEditorCommand.RaiseCanExecuteChanged();
            PasteFromClipboardCommand.RaiseCanExecuteChanged();
        }

        public Task LoadEntryByIdAsync(string id)
        {
            var entry = _allHistory.FirstOrDefault(candidate => candidate.Id == id);
            return LoadEntryAsync(entry);
        }

        private async Task RecordOperationAsync(string action, QuickPasteEntry entry)
        {
            await RecordHistorySafelyAsync(action, [entry.FileName], _storageService.GetFilePath(entry.Id), entry.Id);
        }

        private async Task RecordHistorySafelyAsync(string action, IEnumerable<string> files, string? outputPath, string entryId)
        {
            if (_operationHistory is null) return;
            try
            {
                await _operationHistory.RecordSuccessfulAsync("Quick Paste", action, files, outputPath, entryId);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                ShowToast("Saved, but activity history could not be updated: " + ex.Message, ViewModels.ToastKind.Error);
            }
        }

        private static string GetUniqueOutputPath(string folder, string title, string extension)
        {
            var safeTitle = string.Join("_", title.Split(Path.GetInvalidFileNameChars())).Trim().TrimEnd('.', ' ');
            if (string.IsNullOrWhiteSpace(safeTitle)) safeTitle = "Untitled";
            var candidate = Path.Join(folder, $"{safeTitle}.{extension}");
            for (var suffix = 2; File.Exists(candidate) || Directory.Exists(candidate); suffix++)
                candidate = Path.Join(folder, $"{safeTitle} ({suffix}).{extension}");
            return candidate;
        }
    }
}

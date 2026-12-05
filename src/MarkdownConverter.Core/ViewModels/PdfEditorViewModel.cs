using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MarkdownConverter.Services;
using MarkdownConverter.Platform;

namespace MarkdownConverter.ViewModels
{
    public class PdfEditorViewModel : ViewModelBase, IActiveOperationState
    {
        private readonly PdfEditorService _pdfEditorService;
        private readonly IUiPlatformServices _platformServices;
        private readonly OperationHistoryService? _operationHistory;
        
        private string _filePath = string.Empty;
        private bool _isLoading;
        private bool _isExporting;
        private string _statusText = string.Empty;
        private string _exportSuccessMessage = string.Empty;
        
        private string _replaceTargetPage = string.Empty;
        private string _replaceSourcePage = string.Empty;
        private string _insertBlankPageIndex = string.Empty;

        public ObservableCollection<PdfPageViewModel> Pages { get; } = new ObservableCollection<PdfPageViewModel>();

        public string FilePath
        {
            get => _filePath;
            set
            {
                if (SetProperty(ref _filePath, value))
                {
                    OnPropertyChanged(nameof(HasFile));
                }
            }
        }

        public bool HasFile => !string.IsNullOrWhiteSpace(FilePath);

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (SetProperty(ref _isLoading, value))
                    RaiseAllCanExecuteChanged();
            }
        }

        public bool IsExporting
        {
            get => _isExporting;
            set
            {
                if (SetProperty(ref _isExporting, value))
                    RaiseAllCanExecuteChanged();
            }
        }

        public bool IsOperationActive => IsLoading || IsExporting;

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public string ExportSuccessMessage
        {
            get => _exportSuccessMessage;
            set => SetProperty(ref _exportSuccessMessage, value);
        }

        public string ReplaceTargetPage
        {
            get => _replaceTargetPage;
            set { SetProperty(ref _replaceTargetPage, value); ReplacePageCommand?.RaiseCanExecuteChanged(); }
        }

        public string ReplaceSourcePage
        {
            get => _replaceSourcePage;
            set { SetProperty(ref _replaceSourcePage, value); ReplacePageCommand?.RaiseCanExecuteChanged(); }
        }

        public string InsertBlankPageIndex
        {
            get => _insertBlankPageIndex;
            set { SetProperty(ref _insertBlankPageIndex, value); InsertBlankPageCommand?.RaiseCanExecuteChanged(); }
        }

        public AsyncRelayCommand BrowsePdfCommand { get; }
        public AsyncRelayCommand DeleteSelectedPagesCommand { get; }
        public AsyncRelayCommand ExtractSelectedPagesCommand { get; }
        public AsyncRelayCommand ReverseOrderCommand { get; }
        public AsyncRelayCommand ReplacePageCommand { get; }
        public AsyncRelayCommand DuplicateSelectedCommand { get; }
        public AsyncRelayCommand InsertBlankPageCommand { get; }

        public PdfEditorViewModel(PdfEditorService pdfEditorService, IUiPlatformServices platformServices, OperationHistoryService? operationHistory = null)
        {
            _pdfEditorService = pdfEditorService;
            _platformServices = platformServices;
            _operationHistory = operationHistory;

            BrowsePdfCommand = new AsyncRelayCommand(BrowsePdfAsync, () => !IsOperationActive);
            DeleteSelectedPagesCommand = new AsyncRelayCommand(DeleteSelectedPagesAsync, CanUseSelectedPages);
            ExtractSelectedPagesCommand = new AsyncRelayCommand(ExtractSelectedPagesAsync, CanUseSelectedPages);
            ReverseOrderCommand = new AsyncRelayCommand(ReverseOrderAsync, () => Pages.Count > 0 && !IsOperationActive);
            ReplacePageCommand = new AsyncRelayCommand(ReplacePageAsync, CanReplacePage);
            DuplicateSelectedCommand = new AsyncRelayCommand(DuplicateSelectedAsync, CanUseSelectedPages);
            InsertBlankPageCommand = new AsyncRelayCommand(InsertBlankPageAsync, CanInsertBlankPage);
        }

        private void RaiseAllCanExecuteChanged()
        {
            BrowsePdfCommand?.RaiseCanExecuteChanged();
            DeleteSelectedPagesCommand?.RaiseCanExecuteChanged();
            ExtractSelectedPagesCommand?.RaiseCanExecuteChanged();
            ReverseOrderCommand?.RaiseCanExecuteChanged();
            ReplacePageCommand?.RaiseCanExecuteChanged();
            DuplicateSelectedCommand?.RaiseCanExecuteChanged();
            InsertBlankPageCommand?.RaiseCanExecuteChanged();
        }

        private async Task BrowsePdfAsync()
        {
            if (IsOperationActive)
                return;

            var result = await _platformServices.PickPdfFileAsync();
            if (string.IsNullOrEmpty(result))
                return;

            FilePath = result;
            await LoadPdfPagesAsync();
        }

        private async Task LoadPdfPagesAsync()
        {
            if (IsOperationActive || !HasFile)
                return;

            var filePath = FilePath;
            IsLoading = true;
            Pages.Clear();
            StatusText = "Loading PDF...";
            ExportSuccessMessage = string.Empty;

            try
            {
                await Task.Run(() =>
                {
                    int pageCount = _pdfEditorService.GetPageCount(filePath);
                    for (int i = 0; i < pageCount; i++)
                    {
                        var image = _pdfEditorService.GetPageThumbnail(filePath, i);
                        var vm = new PdfPageViewModel(image);
                        
                        vm.PropertyChanged += (s, e) =>
                        {
                            if (e.PropertyName == nameof(PdfPageViewModel.IsSelected))
                            {
                                _platformServices.PostToUi(() => RaiseAllCanExecuteChanged());
                            }
                        };
                        
                        _platformServices.PostToUi(() => Pages.Add(vm));
                    }
                });
                StatusText = $"Loaded {Pages.Count} pages.";
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                StatusText = $"Error loading PDF: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
                RaiseAllCanExecuteChanged();
            }
        }

        private bool CanUseSelectedPages()
        {
            return Pages.Any(p => p.IsSelected) && !IsOperationActive;
        }

        private bool CanReplacePage()
        {
            return !IsOperationActive && Pages.Count > 0 &&
                   int.TryParse(ReplaceTargetPage, out int t) && t >= 1 && t <= Pages.Count &&
                   int.TryParse(ReplaceSourcePage, out int s) && s >= 1 && s <= Pages.Count &&
                   t != s;
        }

        private bool CanInsertBlankPage()
        {
            return !IsOperationActive && Pages.Count > 0 &&
                   int.TryParse(InsertBlankPageIndex, out int idx) && idx >= 1 && idx <= Pages.Count + 1;
        }

        private async Task DeleteSelectedPagesAsync()
        {
            var selectedPages = Pages.Where(p => p.IsSelected).Select(p => p.PageNumber).ToList();
            if (!selectedPages.Any())
                return;

            var filePath = FilePath;

            IsExporting = true;
            DeleteSelectedPagesCommand.RaiseCanExecuteChanged();
            StatusText = $"Exporting PDF, removing {selectedPages.Count} pages...";
            ExportSuccessMessage = string.Empty;

            try
            {
                var outputPath = await Task.Run(() => _pdfEditorService.DeletePagesAndExport(filePath, selectedPages));
                await RecordOperationSafelyAsync("Delete pages", filePath, outputPath);
                ExportSuccessMessage = $"Saved to: {outputPath}";
                StatusText = "Export successful.";
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                StatusText = $"Error exporting PDF: {ex.Message}";
            }
            finally
            {
                IsExporting = false;
                RaiseAllCanExecuteChanged();
            }
        }

        private async Task ExtractSelectedPagesAsync()
        {
            var filePath = FilePath;
            var selectedPages = Pages.Where(p => p.IsSelected).Select(p => p.PageNumber).ToArray();
            await RunExportActionAsync(
                filePath,
                "Extract pages",
                "Exporting selected pages...",
                () => _pdfEditorService.ExtractPagesAndExport(filePath, selectedPages)
            );
        }

        private async Task ReverseOrderAsync()
        {
            var filePath = FilePath;
            await RunExportActionAsync(
                filePath,
                "Reverse page order",
                "Reversing page order...",
                () => _pdfEditorService.ReverseOrderAndExport(filePath)
            );
        }

        private async Task ReplacePageAsync()
        {
            int target = int.Parse(ReplaceTargetPage);
            int source = int.Parse(ReplaceSourcePage);
            var filePath = FilePath;
            await RunExportActionAsync(
                filePath,
                "Replace page",
                $"Replacing page {target} with page {source}...",
                () => _pdfEditorService.ReplacePageAndExport(filePath, target, source)
            );
        }

        private async Task DuplicateSelectedAsync()
        {
            var filePath = FilePath;
            var selectedPages = Pages.Where(p => p.IsSelected).Select(p => p.PageNumber).ToArray();
            await RunExportActionAsync(
                filePath,
                "Duplicate pages",
                "Duplicating selected pages...",
                () => _pdfEditorService.DuplicatePagesAndExport(filePath, selectedPages)
            );
        }

        private async Task InsertBlankPageAsync()
        {
            int idx = int.Parse(InsertBlankPageIndex);
            var filePath = FilePath;
            await RunExportActionAsync(
                filePath,
                "Insert blank page",
                $"Inserting blank page at {idx}...",
                () => _pdfEditorService.InsertBlankPageAndExport(filePath, idx)
            );
        }

        private async Task RunExportActionAsync(string inputPath, string action, string statusText, Func<string> exportFunc)
        {
            IsExporting = true;
            RaiseAllCanExecuteChanged();
            StatusText = statusText;
            ExportSuccessMessage = string.Empty;

            try
            {
                var outputPath = await Task.Run(exportFunc);
                await RecordOperationSafelyAsync(action, inputPath, outputPath);
                ExportSuccessMessage = $"Saved to: {outputPath}";
                StatusText = "Export successful.";
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                StatusText = $"Error exporting PDF: {ex.Message}";
            }
            finally
            {
                IsExporting = false;
                RaiseAllCanExecuteChanged();
            }
        }

        private async Task RecordOperationSafelyAsync(string action, string inputPath, string outputPath)
        {
            if (_operationHistory is null) return;
            try
            {
                await _operationHistory.RecordSuccessfulAsync(
                    "PDF Editor", action, [Path.GetFileName(inputPath)], outputPath);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                System.Diagnostics.Trace.TraceError($"Could not record PDF Editor activity: {ex.Message}");
            }
        }
    }
}

using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MarkdownConverter.Services;
using MarkdownConverter.Platform;

namespace MarkdownConverter.ViewModels
{
    public class ImageToPdfViewModel : ViewModelBase, IActiveOperationState
    {
        private readonly ImageToPdfService _imageToPdfService;
        private readonly IUiPlatformServices _platformServices;
        private readonly OperationHistoryService? _operationHistory;
        
        private string _statusText = "Ready";
        private bool _isProcessing;

        public ObservableCollection<ImageItemViewModel> Images { get; } = new ObservableCollection<ImageItemViewModel>();

        public bool HasImages => Images.Count > 0;
        public bool IsEmpty => Images.Count == 0;
        public bool HasSelection => Images.Any(i => i.IsSelected);
        public bool HasSingleSelection => Images.Count(i => i.IsSelected) == 1;

        public double SelectedRotationDegrees
        {
            get => Images.FirstOrDefault(i => i.IsSelected)?.RotationDegrees ?? 0;
            set
            {
                var selected = Images.Where(i => i.IsSelected).ToList();
                if (selected.Count != 1)
                {
                    return;
                }

                selected[0].RotationDegrees = value;
                OnPropertyChanged(nameof(SelectedRotationDegrees));
            }
        }

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public bool IsProcessing
        {
            get => _isProcessing;
            set
            {
                if (SetProperty(ref _isProcessing, value))
                {
                    RaiseCommandStates();
                }
            }
        }

        public bool IsOperationActive => IsProcessing;

        public AsyncRelayCommand BrowseImagesCommand { get; }
        public RelayCommand RemoveSelectedCommand { get; }
        public RelayCommand ClearAllCommand { get; }
        public RelayCommand MoveUpCommand { get; }
        public RelayCommand MoveDownCommand { get; }
        public RelayCommand RotateLeftCommand { get; }
        public RelayCommand RotateRightCommand { get; }
        public AsyncRelayCommand CombineToPdfCommand { get; }

        public ImageToPdfViewModel(ImageToPdfService imageToPdfService, IUiPlatformServices platformServices, OperationHistoryService? operationHistory = null)
        {
            _imageToPdfService = imageToPdfService;
            _platformServices = platformServices;
            _operationHistory = operationHistory;
            Images.CollectionChanged += Images_CollectionChanged;

            BrowseImagesCommand = new AsyncRelayCommand(BrowseImagesAsync, () => !IsProcessing);
            RemoveSelectedCommand = new RelayCommand(_ => RemoveSelected(), _ => !IsProcessing && Images.Any(i => i.IsSelected));
            ClearAllCommand = new RelayCommand(_ => ClearAll(), _ => !IsProcessing && Images.Count > 0);
            MoveUpCommand = new RelayCommand(_ => MoveUp(), _ => CanMoveUp());
            MoveDownCommand = new RelayCommand(_ => MoveDown(), _ => CanMoveDown());
            RotateLeftCommand = new RelayCommand(_ => RotateSelected(-90), _ => !IsProcessing && HasSelection);
            RotateRightCommand = new RelayCommand(_ => RotateSelected(90), _ => !IsProcessing && HasSelection);
            CombineToPdfCommand = new AsyncRelayCommand(CombineToPdfAsync, () => !IsProcessing && Images.Count > 0);
        }

        private void RaiseCommandStates()
        {
            BrowseImagesCommand.RaiseCanExecuteChanged();
            RemoveSelectedCommand.RaiseCanExecuteChanged();
            ClearAllCommand.RaiseCanExecuteChanged();
            MoveUpCommand.RaiseCanExecuteChanged();
            MoveDownCommand.RaiseCanExecuteChanged();
            RotateLeftCommand.RaiseCanExecuteChanged();
            RotateRightCommand.RaiseCanExecuteChanged();
            CombineToPdfCommand.RaiseCanExecuteChanged();
        }

        private void Images_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(HasImages));
            OnPropertyChanged(nameof(IsEmpty));
            OnPropertyChanged(nameof(HasSelection));
            OnPropertyChanged(nameof(HasSingleSelection));
            OnPropertyChanged(nameof(SelectedRotationDegrees));
            RaiseCommandStates();
        }

        public void HookItemPropertyChanged(ImageItemViewModel item)
        {
            item.PropertyChanged -= Item_PropertyChanged;
            item.PropertyChanged += Item_PropertyChanged;
        }

        private void Item_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ImageItemViewModel.IsSelected))
            {
                OnPropertyChanged(nameof(HasSelection));
                OnPropertyChanged(nameof(HasSingleSelection));
                OnPropertyChanged(nameof(SelectedRotationDegrees));
                RaiseCommandStates();
            }

            if (e.PropertyName == nameof(ImageItemViewModel.RotationDegrees))
            {
                OnPropertyChanged(nameof(SelectedRotationDegrees));
                RaiseCommandStates();
            }
        }

        private async Task BrowseImagesAsync()
        {
            var files = await _platformServices.PickImageFilesAsync();
            if (files != null && files.Length > 0)
            {
                foreach (var vm in files.Select(file => new ImageItemViewModel(file)))
                {
                    HookItemPropertyChanged(vm);
                    Images.Add(vm);
                }
                StatusText = $"Added {files.Length} images. Total: {Images.Count}";
                RaiseCommandStates();
            }
        }

        private void RemoveSelected()
        {
            var selected = Images.Where(i => i.IsSelected).ToList();
            foreach (var item in selected)
            {
                item.PropertyChanged -= Item_PropertyChanged;
                Images.Remove(item);
            }
            StatusText = $"Removed {selected.Count} images. Total: {Images.Count}";
            RaiseCommandStates();
        }

        private void ClearAll()
        {
            foreach(var item in Images)
            {
                item.PropertyChanged -= Item_PropertyChanged;
            }
            Images.Clear();
            StatusText = "Cleared all images.";
            RaiseCommandStates();
        }

        private bool CanMoveUp()
        {
            if (IsProcessing) return false;
            var selected = Images.Where(i => i.IsSelected).ToList();
            if (selected.Count != 1) return false;
            return Images.IndexOf(selected[0]) > 0;
        }

        private void MoveUp()
        {
            var item = Images.Single(i => i.IsSelected);
            int idx = Images.IndexOf(item);
            if (idx > 0)
            {
                Images.Move(idx, idx - 1);
            }
            RaiseCommandStates();
        }

        private bool CanMoveDown()
        {
            if (IsProcessing) return false;
            var selected = Images.Where(i => i.IsSelected).ToList();
            if (selected.Count != 1) return false;
            return Images.IndexOf(selected[0]) < Images.Count - 1;
        }

        private void MoveDown()
        {
            var item = Images.Single(i => i.IsSelected);
            int idx = Images.IndexOf(item);
            if (idx < Images.Count - 1)
            {
                Images.Move(idx, idx + 1);
            }
            RaiseCommandStates();
        }

        private void RotateSelected(double deltaDegrees)
        {
            var selected = Images.Where(i => i.IsSelected).ToList();
            if (selected.Count == 0)
            {
                return;
            }

            foreach (var item in selected)
            {
                item.RotateBy(deltaDegrees);
            }

            StatusText = selected.Count == 1
                ? $"Rotated {selected[0].FileName} to {selected[0].RotationDegrees:0}°."
                : $"Rotated {selected.Count} images by {deltaDegrees:0}°.";

            OnPropertyChanged(nameof(SelectedRotationDegrees));
            RaiseCommandStates();
        }

        public void MoveItem(ImageItemViewModel source, ImageItemViewModel target)
        {
            if (IsProcessing || ReferenceEquals(source, target))
            {
                return;
            }

            int sourceIndex = Images.IndexOf(source);
            int targetIndex = Images.IndexOf(target);
            if (sourceIndex < 0 || targetIndex < 0 || sourceIndex == targetIndex)
            {
                return;
            }

            Images.Move(sourceIndex, targetIndex);
            StatusText = $"Moved {source.FileName} to position {targetIndex + 1}.";
            RaiseCommandStates();
        }

        private async Task CombineToPdfAsync()
        {
            try
            {
                var initialName = Images.FirstOrDefault()?.FileName;
                initialName = !string.IsNullOrEmpty(initialName) 
                    ? Path.GetFileNameWithoutExtension(initialName) + "_combined" 
                    : "combined";

                var outputPath = await _platformServices.SavePdfFileAsync(initialName);
                if (string.IsNullOrEmpty(outputPath)) return; // Canceled

                IsProcessing = true;
                StatusText = "Combining images to PDF...";
                var conversionInputs = Images
                    .Select(image => (image.FilePath, image.RotationDegrees))
                    .ToArray();

                await Task.Run(() =>
                {
                    _imageToPdfService.CombineImagesToPdf(
                        conversionInputs,
                        outputPath);
                });

                if (_operationHistory is not null)
                {
                    try
                    {
                        await _operationHistory.RecordSuccessfulAsync(
                            "Image to PDF", "Combine to PDF",
                            conversionInputs.Select(input => Path.GetFileName(input.FilePath)), outputPath);
                    }
                    catch (Exception historyError) when (historyError is not OperationCanceledException)
                    {
                        System.Diagnostics.Trace.TraceError($"Could not record Image to PDF activity: {historyError.Message}");
                    }
                }

                StatusText = $"Saved PDF to: {outputPath}";
                await _platformServices.ShowMessageAsync("PDF successfully created!", ToastKind.Success);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                StatusText = $"Error: {ex.Message}";
                await _platformServices.ShowMessageAsync($"Failed to create PDF:\n{ex.Message}", ToastKind.Error);
            }
            finally
            {
                IsProcessing = false;
            }
        }
    }
}

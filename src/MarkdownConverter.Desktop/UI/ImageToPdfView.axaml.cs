using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using MarkdownConverter.Desktop.Services;
using MarkdownConverter.Services;
using MarkdownConverter.ViewModels;
using System;
using System.Collections.Specialized;
using System.Linq;
using Avalonia.Controls.Primitives;

namespace MarkdownConverter.Desktop.UI
{
    public partial class ImageToPdfView : UserControl, IDisposable
    {
        private Point? _dragStartPoint;
        private ImageItemViewModel? _dragSourceItem;

        public ImageToPdfView() : this(MainWindowOwnerProvider.GetMainWindow)
        {
        }

        public ImageToPdfView(Func<Window?> getOwner)
        {
            ArgumentNullException.ThrowIfNull(getOwner);
            InitializeComponent();
            
            var platformServices = new AvaloniaUiPlatformServices(getOwner);
            var imageToPdfService = new ImageToPdfService();
            var viewModel = new ImageToPdfViewModel(imageToPdfService, platformServices);
            
            viewModel.Images.CollectionChanged += Images_CollectionChanged;
            
            DataContext = viewModel;
        }

        private void Images_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems != null)
            {
                foreach (ImageItemViewModel item in e.OldItems)
                {
                    (item.UiThumbnail as IDisposable)?.Dispose();
                    item.UiThumbnail = null;
                }
            }

            if (e.NewItems != null)
            {
                foreach (ImageItemViewModel item in e.NewItems)
                {
                    if (item.UiThumbnail == null && !string.IsNullOrEmpty(item.FilePath))
                    {
                        try
                        {
                            using var stream = System.IO.File.OpenRead(item.FilePath);
                            item.UiThumbnail = Bitmap.DecodeToWidth(stream, 300);
                        }
                        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to load thumbnail: {ex.Message}");
                        }
                    }
                }
            }
        }

        private ImageToPdfViewModel? ViewModel => DataContext as ImageToPdfViewModel;

        private void ImageCard_PointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (sender is not Control control || e.GetCurrentPoint(control).Properties.IsLeftButtonPressed == false)
            {
                return;
            }

            _dragStartPoint = e.GetPosition(this);
            _dragSourceItem = control.DataContext as ImageItemViewModel;
        }

        private async void ImageCard_PointerMoved(object? sender, PointerEventArgs e)
        {
            if (_dragStartPoint is null
                || _dragSourceItem is null
                || sender is not Control control
                || ViewModel?.IsProcessing != false
                || !e.GetCurrentPoint(control).Properties.IsLeftButtonPressed)
            {
                return;
            }

            var currentPoint = e.GetPosition(this);
            if (Math.Abs(currentPoint.X - _dragStartPoint.Value.X) < 6
                && Math.Abs(currentPoint.Y - _dragStartPoint.Value.Y) < 6)
            {
                return;
            }

            var dragData = new DataObject();
            dragData.Set("application/x-markdownconverter-image-path", _dragSourceItem.FilePath);
            dragData.Set(DataFormats.Text, _dragSourceItem.FilePath);

            await DragDrop.DoDragDrop(e, dragData, DragDropEffects.Move);

            _dragStartPoint = null;
            _dragSourceItem = null;
        }

        private void ImageCard_DragOver(object? sender, DragEventArgs e)
        {
            e.DragEffects = CanReorderCard(sender, e) ? DragDropEffects.Move : DragDropEffects.None;
            e.Handled = true;
        }

        private void ImageCard_Drop(object? sender, DragEventArgs e)
        {
            if (ViewModel is not { IsProcessing: false } viewModel
                || sender is not Control control
                || control.DataContext is not ImageItemViewModel targetItem)
            {
                e.Handled = true;
                return;
            }

            var sourcePath = e.Data.Get("application/x-markdownconverter-image-path") as string
                ?? e.Data.Get(DataFormats.Text) as string;

            if (string.IsNullOrWhiteSpace(sourcePath))
            {
                e.Handled = true;
                return;
            }

            var sourceItem = viewModel.Images.FirstOrDefault(i => string.Equals(i.FilePath, sourcePath, StringComparison.OrdinalIgnoreCase));
            if (sourceItem != null)
            {
                viewModel.MoveItem(sourceItem, targetItem);
            }

            e.Handled = true;
        }

        private bool CanReorderCard(object? sender, DragEventArgs e)
        {
            if (ViewModel?.IsProcessing != false
                || sender is not Control control
                || control.DataContext is not ImageItemViewModel targetItem)
            {
                return false;
            }

            var sourcePath = e.Data.Get("application/x-markdownconverter-image-path") as string
                ?? e.Data.Get(DataFormats.Text) as string;

            if (string.IsNullOrWhiteSpace(sourcePath))
            {
                return false;
            }

            return !string.Equals(sourcePath, targetItem.FilePath, StringComparison.OrdinalIgnoreCase);
        }

        public void Dispose()
        {
            if (DataContext is not ImageToPdfViewModel viewModel)
            {
                return;
            }

            viewModel.Images.CollectionChanged -= Images_CollectionChanged;
            foreach (var image in viewModel.Images)
            {
                (image.UiThumbnail as IDisposable)?.Dispose();
                image.UiThumbnail = null;
            }
        }
    }
}


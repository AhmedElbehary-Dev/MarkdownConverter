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
        private readonly ThumbnailOwnership<ImageItemViewModel> _thumbnails = new(
            item => item.UiThumbnail as IDisposable,
            (item, resource) => item.UiThumbnail = resource,
            CreateThumbnail);
        private const string DragIdentityFormat = "application/x-markdownconverter-image-id";

        public ImageToPdfView() : this(MainWindowOwnerProvider.GetMainWindow)
        {
        }

        public ImageToPdfView(Func<Window?> getOwner, OperationHistoryService? operationHistory = null)
        {
            ArgumentNullException.ThrowIfNull(getOwner);
            InitializeComponent();
            
            var platformServices = new AvaloniaUiPlatformServices(getOwner);
            var imageToPdfService = new ImageToPdfService();
            var viewModel = new ImageToPdfViewModel(imageToPdfService, platformServices, operationHistory);
            
            viewModel.Images.CollectionChanged += Images_CollectionChanged;
            
            DataContext = viewModel;
        }

        private void Images_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (ViewModel is not { } viewModel)
            {
                return;
            }

            _thumbnails.Reconcile(viewModel.Images);
        }

        private static IDisposable? CreateThumbnail(ImageItemViewModel item)
        {
            if (string.IsNullOrEmpty(item.FilePath))
                return null;

            try
            {
                using var stream = System.IO.File.OpenRead(item.FilePath);
                return Bitmap.DecodeToWidth(stream, 300);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load thumbnail: {ex.Message}");
                return null;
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
            dragData.Set(DragIdentityFormat, _dragSourceItem.Id.ToString("N"));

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

            if (!TryGetDragIdentity(e, out var sourceId))
            {
                e.Handled = true;
                return;
            }

            var sourceItem = viewModel.Images.FirstOrDefault(i => i.Id == sourceId);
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

            if (!TryGetDragIdentity(e, out var sourceId))
            {
                return false;
            }

            return sourceId != targetItem.Id;
        }

        private static bool TryGetDragIdentity(DragEventArgs e, out Guid identity)
        {
            var value = e.Data.Get(DragIdentityFormat) as string;
            return Guid.TryParseExact(value, "N", out identity);
        }

        public void Dispose()
        {
            if (DataContext is ImageToPdfViewModel viewModel)
            {
                viewModel.Images.CollectionChanged -= Images_CollectionChanged;
            }
            _thumbnails.Dispose();
        }
    }
}


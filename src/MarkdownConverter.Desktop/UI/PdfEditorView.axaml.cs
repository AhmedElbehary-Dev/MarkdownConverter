using Avalonia.Controls;
using Avalonia.Interactivity;
using MarkdownConverter.Desktop.Services;
using MarkdownConverter.Services;
using MarkdownConverter.ViewModels;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System.Runtime.InteropServices;
using MarkdownConverter.Models;
using System.Collections.Specialized;
using System;
using Avalonia.Controls.Primitives;

namespace MarkdownConverter.Desktop.UI
{
    public partial class PdfEditorView : UserControl, IDisposable
    {
        private readonly ThumbnailOwnership<PdfPageViewModel> _thumbnails = new(
            item => item.UiThumbnail as IDisposable,
            (item, resource) => item.UiThumbnail = resource,
            CreateThumbnail);
        public Action<string>? NavigationRequested { get; set; }

        public PdfEditorView() : this(MainWindowOwnerProvider.GetMainWindow)
        {
        }

        public PdfEditorView(Func<Window?> getOwner, OperationHistoryService? operationHistory = null)
        {
            ArgumentNullException.ThrowIfNull(getOwner);
            InitializeComponent();
            
            var platformServices = new AvaloniaUiPlatformServices(getOwner);
            var pdfEditorService = new PdfEditorService();
            var viewModel = new PdfEditorViewModel(pdfEditorService, platformServices, operationHistory);
            
            viewModel.Pages.CollectionChanged += Pages_CollectionChanged;
            
            DataContext = viewModel;
        }

        private void Pages_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (DataContext is not PdfEditorViewModel viewModel)
            {
                return;
            }

            _thumbnails.Reconcile(viewModel.Pages);
        }

        private static IDisposable? CreateThumbnail(PdfPageViewModel item)
        {
            if (item.Image == null)
                return null;

            try
            {
                return CreateBitmapFromBgra(item.Image);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to create PDF page thumbnail: {ex.Message}");
                return null;
            }
        }

        private static Bitmap CreateBitmapFromBgra(PdfPageImage image)
        {
            var writeableBitmap = new WriteableBitmap(
                new Avalonia.PixelSize(image.Width, image.Height),
                new Avalonia.Vector(96, 96),
                PixelFormat.Bgra8888,
                AlphaFormat.Premul);

            using (var frameBuffer = writeableBitmap.Lock())
            {
                Marshal.Copy(image.BgraPixels, 0, frameBuffer.Address, image.BgraPixels.Length);
            }
            return writeableBitmap;
        }

        private void Image_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
        {
            if (sender is Image img && img.DataContext is PdfPageViewModel vm)
            {
                var overlay = this.FindControl<Grid>("OverlayGrid");
                var largeImage = this.FindControl<Image>("LargeImagePreview");
                
                if (overlay != null && largeImage != null)
                {
                    largeImage.Source = vm.UiThumbnail as Avalonia.Media.IImage;
                    overlay.IsVisible = true;
                }
            }
        }

        private void Overlay_PointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
        {
            var overlay = this.FindControl<Grid>("OverlayGrid");
            if (overlay != null) overlay.IsVisible = false;
        }

        private void OverlayClose_Click(object? sender, RoutedEventArgs e)
        {
            var overlay = this.FindControl<Grid>("OverlayGrid");
            if (overlay != null) overlay.IsVisible = false;
        }

        private void CombineImages_Click(object? sender, RoutedEventArgs e)
        {
            NavigationRequested?.Invoke("imagepdf");
        }

        private void Compressor_Click(object? sender, RoutedEventArgs e)
        {
            NavigationRequested?.Invoke("compressor");
        }

        public void Dispose()
        {
            if (DataContext is PdfEditorViewModel viewModel)
            {
                viewModel.Pages.CollectionChanged -= Pages_CollectionChanged;
            }
            _thumbnails.Dispose();
        }
    }
}


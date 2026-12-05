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
        public Action<string>? NavigationRequested { get; set; }

        public PdfEditorView() : this(MainWindowOwnerProvider.GetMainWindow)
        {
        }

        public PdfEditorView(Func<Window?> getOwner)
        {
            ArgumentNullException.ThrowIfNull(getOwner);
            InitializeComponent();
            
            var platformServices = new AvaloniaUiPlatformServices(getOwner);
            var pdfEditorService = new PdfEditorService();
            var viewModel = new PdfEditorViewModel(pdfEditorService, platformServices);
            
            viewModel.Pages.CollectionChanged += Pages_CollectionChanged;
            
            DataContext = viewModel;
        }

        private void Pages_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems != null)
            {
                foreach (PdfPageViewModel item in e.OldItems)
                {
                    (item.UiThumbnail as IDisposable)?.Dispose();
                    item.UiThumbnail = null;
                }
            }

            if (e.NewItems != null)
            {
                foreach (PdfPageViewModel item in e.NewItems)
                {
                    if (item.Image != null && item.UiThumbnail == null)
                    {
                        try
                        {
                            item.UiThumbnail = CreateBitmapFromBgra(item.Image);
                        }
                        catch (Exception ex) when (ex is not OperationCanceledException)
                        {
                            // In case of any mapping or memory errors
                            System.Diagnostics.Debug.WriteLine($"Failed to create bitmap: {ex.Message}");
                        }
                    }
                }
            }
        }

        private Bitmap CreateBitmapFromBgra(PdfPageImage image)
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
            if (DataContext is not PdfEditorViewModel viewModel)
            {
                return;
            }

            viewModel.Pages.CollectionChanged -= Pages_CollectionChanged;
            foreach (var page in viewModel.Pages)
            {
                (page.UiThumbnail as IDisposable)?.Dispose();
                page.UiThumbnail = null;
            }
        }
    }
}


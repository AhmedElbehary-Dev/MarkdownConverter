using System;
using System.Collections.Generic;
using System.Linq;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace MarkdownConverter.Services
{
    public class ImageToPdfService
    {
        static ImageToPdfService()
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }

        public void CombineImagesToPdf(IEnumerable<(string ImagePath, double RotationDegrees)> images, string outputPath)
        {
            using var document = new PdfDocument();

            foreach (var image in images.Where(i => !string.IsNullOrWhiteSpace(i.ImagePath)))
            {
                var page = document.AddPage();
                page.Size = PdfSharp.PageSize.A4;
                page.Orientation = PdfSharp.PageOrientation.Portrait;

                using var xImage = XImage.FromFile(image.ImagePath);
                using var gfx = XGraphics.FromPdfPage(page);

                double width = xImage.PixelWidth;
                double height = xImage.PixelHeight;
                double pageW = page.Width.Point;
                double pageH = page.Height.Point;
                double normalizedRotation = NormalizeRotation(image.RotationDegrees);
                double radians = normalizedRotation * Math.PI / 180d;
                double absCos = Math.Abs(Math.Cos(radians));
                double absSin = Math.Abs(Math.Sin(radians));
                double rotatedWidth = (width * absCos) + (height * absSin);
                double rotatedHeight = (width * absSin) + (height * absCos);
                double scale = Math.Min(pageW / rotatedWidth, pageH / rotatedHeight);

                double drawWidth = width * scale;
                double drawHeight = height * scale;
                double centerX = pageW / 2;
                double centerY = pageH / 2;

                var state = gfx.Save();
                gfx.TranslateTransform(centerX, centerY);
                if (normalizedRotation != 0)
                {
                    gfx.RotateTransform(normalizedRotation);
                }

                gfx.DrawImage(xImage, -drawWidth / 2, -drawHeight / 2, drawWidth, drawHeight);
                gfx.Restore(state);
            }

            document.Save(outputPath);
        }

        private static double NormalizeRotation(double rotationDegrees)
        {
            var normalized = rotationDegrees % 360;
            if (normalized < 0)
            {
                normalized += 360;
            }

            return normalized;
        }
    }
}

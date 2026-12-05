using System.IO;
using System;

namespace MarkdownConverter.ViewModels
{
    public class ImageItemViewModel : ViewModelBase
    {
        private bool _isSelected;
        private object? _uiThumbnail;
        private double _rotationDegrees;

        public string FilePath { get; }
        public string FileName { get; }
        public Guid Id { get; } = Guid.NewGuid();

        public object? UiThumbnail 
        { 
            get => _uiThumbnail; 
            set => SetProperty(ref _uiThumbnail, value); 
        }

        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        public double RotationDegrees
        {
            get => _rotationDegrees;
            set => SetProperty(ref _rotationDegrees, NormalizeRotation(value));
        }

        public ImageItemViewModel(string filePath)
        {
            FilePath = filePath;
            FileName = Path.GetFileName(filePath);
        }

        public void RotateBy(double deltaDegrees)
        {
            RotationDegrees = NormalizeRotation(RotationDegrees + deltaDegrees);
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

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MarkdownConverter.ViewModels;

namespace MarkdownConverter.UI;

public sealed class MessageDialogWindow : Window
{
    public MessageDialogWindow(string message, ToastKind kind)
    {
        Width = 420;
        Height = 240;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        CanResize = false;
        SystemDecorations = SystemDecorations.None;
        Background = Brushes.Transparent;
        TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };

        var isError = kind == ToastKind.Error;
        var isSuccess = kind == ToastKind.Success;
        var accentColor = isError
            ? Color.Parse("#F08D98")
            : isSuccess ? Color.Parse("#70D4AA") : Color.Parse("#A596FF");
        var accentBrush = new SolidColorBrush(accentColor);
        var iconText = isError ? "!" : isSuccess ? "✓" : "i";
        var titleText = isError ? "Error" : isSuccess ? "Success" : "Information";

        var okButton = new Button
        {
            Content = "OK",
            HorizontalAlignment = HorizontalAlignment.Right,
            Foreground = Brushes.White,
            FontWeight = FontWeight.Medium,
            FontSize = 12,
            Padding = new Thickness(24, 5),
            CornerRadius = new CornerRadius(8),
            Cursor = new Cursor(StandardCursorType.Hand)
        };
        okButton.Classes.Add("primary");
        okButton.Click += (_, _) => Close();

        var copyButton = new Button
        {
            Content = "Copy",
            Foreground = Brushes.White,
            FontWeight = FontWeight.Medium,
            FontSize = 12,
            Padding = new Thickness(12, 5),
            CornerRadius = new CornerRadius(8),
            Cursor = new Cursor(StandardCursorType.Hand),
            HorizontalAlignment = HorizontalAlignment.Left,
            IsVisible = isError
        };
        copyButton.Classes.Add("secondary");
        copyButton.Click += async (_, _) => 
        {
            if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard)
            {
                await clipboard.SetTextAsync(message);
                var originalContent = copyButton.Content;
                copyButton.Content = "✓ Copied";
                await System.Threading.Tasks.Task.Delay(2000);
                copyButton.Content = originalContent;
            }
        };

        var messageText = new SelectableTextBlock
        {
            Text = message,
            TextWrapping = TextWrapping.Wrap,
            Foreground = new SolidColorBrush(Color.Parse("#A0A6B4")),
            FontSize = 12,
            LineHeight = 18
        };

        Content = new Border
        {
            Background = new SolidColorBrush(Color.Parse("#191D26")),
            CornerRadius = new CornerRadius(12),
            BorderBrush = new SolidColorBrush(Color.Parse("#2D3340")),
            BorderThickness = new Thickness(1),
            Margin = new Thickness(16),
            Padding = new Thickness(20),
            BoxShadow = BoxShadows.Parse("0 12 30 0 #40000000"),
            Child = new Grid
            {
                RowDefinitions = new RowDefinitions("Auto, *, Auto"),
                Children =
                {
                    // Header
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        Margin = new Thickness(0, 0, 0, 16),
                        Spacing = 12,
                        Children =
                        {
                            new Border
                            {
                                Width = 36,
                                Height = 36,
                                CornerRadius = new CornerRadius(18),
                                Background = new SolidColorBrush(accentColor, 0.15),
                                Child = new TextBlock
                                {
                                    Text = iconText,
                                    Foreground = accentBrush,
                        FontSize = 16,
                                    FontWeight = FontWeight.Bold,
                                    HorizontalAlignment = HorizontalAlignment.Center,
                                    VerticalAlignment = VerticalAlignment.Center
                                }
                            },
                            new TextBlock
                            {
                                Text = titleText,
                                FontWeight = FontWeight.SemiBold,
                                Foreground = Brushes.White,
                                FontSize = 17,
                                VerticalAlignment = VerticalAlignment.Center
                            }
                        }
                    },
                    // Message
                    new ScrollViewer
                    {
                        [Grid.RowProperty] = 1,
                        Margin = new Thickness(0, 0, 0, 16),
                        Content = messageText
                    },
                    // Buttons
                    new Grid
                    {
                        [Grid.RowProperty] = 2,
                        Children =
                        {
                            copyButton,
                            okButton
                        }
                    }
                }
            }
        };

        if (Content is Border { Child: Grid grid })
        {
            // Enable dragging the custom window
            grid.PointerPressed += (sender, e) =>
            {
                if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                {
                    BeginMoveDrag(e);
                }
            };
        }
    }
}

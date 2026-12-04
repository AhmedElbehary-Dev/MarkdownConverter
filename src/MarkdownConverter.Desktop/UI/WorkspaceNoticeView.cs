using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace MarkdownConverter.Desktop.UI;

public sealed class WorkspaceNoticeView : UserControl
{
    public WorkspaceNoticeView(string title, string message)
    {
        Content = new Grid
        {
            Margin = new Avalonia.Thickness(24),
            Children =
            {
                new StackPanel
                {
                    Spacing = 10,
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = title,
                            FontSize = 20,
                            FontWeight = FontWeight.SemiBold
                        },
                        new TextBlock
                        {
                            Text = message,
                            FontSize = 13,
                            Foreground = new SolidColorBrush(Color.Parse("#A0A6B4")),
                            TextWrapping = TextWrapping.Wrap,
                            MaxWidth = 600
                        }
                    }
                }
            }
        };
    }
}

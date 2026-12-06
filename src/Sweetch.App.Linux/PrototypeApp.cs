using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Sweetch.App.Activation;
using Sweetch.Core;

namespace Sweetch.App;

public sealed class PrototypeApp : Application
{
    internal static string[] Selection { get; set; } = [];
    internal static ActivationChannel? Channel { get; set; }

    public override void Initialize() => Styles.Add(new FluentTheme());

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new Window
            {
                Title = "Sweetch",
                Width = 440,
                Height = 440,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = new SolidColorBrush(Color.Parse("#171922")),
            };

            window.KeyDown += (_, e) =>
            {
                if (e.Key == Key.Escape)
                    window.Close();
            };
            window.Opened += (_, _) => ActivationLog.Info("window opened");
            desktop.MainWindow = window;
            ShowSelection(window, Selection);
            Channel?.Listen(paths => Dispatcher.UIThread.Post(() =>
            {
                ShowSelection(window, paths);
                window.WindowState = WindowState.Normal;
                window.Activate();
            }));
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void ShowSelection(Window window, string[] paths)
    {
        var items = paths.Select(path => new FileItem(path)).ToArray();
        var folders = items.Count(item => item.IsDirectory);
        window.Content = new Grid
        {
            Children =
            {
                new Ellipse { Margin = new Thickness(24), Fill = new SolidColorBrush(Color.Parse("#373248")) },
                new Ellipse { Margin = new Thickness(116), Fill = new SolidColorBrush(Color.Parse("#171922")) },
                new TextBlock
                {
                    Text = $"Файлы: {items.Length - folders}\nПапки: {folders}",
                    Foreground = Brushes.White,
                    FontSize = 22,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
                },
            },
        };
        ActivationLog.Info($"window selection files={items.Length - folders} folders={folders}");
    }
}

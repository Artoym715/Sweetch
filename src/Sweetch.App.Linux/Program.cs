using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Sweetch.App.Activation;

namespace Sweetch.App;

internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        var session = Environment.GetEnvironmentVariable("XDG_SESSION_TYPE");
        var display = Environment.GetEnvironmentVariable("DISPLAY");
        var wayland = Environment.GetEnvironmentVariable("WAYLAND_DISPLAY");
        var selection = Selection.Parse(args);
        ActivationLog.Info($"startup version={typeof(Program).Assembly.GetName().Version} architecture={RuntimeInformation.ProcessArchitecture} session={session ?? "unknown"} items={selection.Length}");

        if (selection.Length == 0)
            return ActivationLog.Fail("selection", "Select at least one local file or directory.");

        if (string.IsNullOrEmpty(display) && string.IsNullOrEmpty(wayland))
            return ActivationLog.Fail("display", "Neither DISPLAY nor WAYLAND_DISPLAY is available.");

        try
        {
            using var instance = new ActivationChannel(display, wayland);
            if (!instance.IsPrimary)
            {
                instance.Send(selection);
                ActivationLog.Info($"forwarded items={selection.Length}");
                return 0;
            }

            PrototypeApp.Selection = selection;
            PrototypeApp.Channel = instance;
            var builder = AppBuilder.Configure<PrototypeApp>().UsePlatformDetect();
            if (!string.IsNullOrEmpty(wayland))
            {
                if (string.IsNullOrEmpty(display))
                    builder.UseWayland();
                else
                    builder.UseWaylandWithFallback();
            }

            return builder.StartWithClassicDesktopLifetime([], ShutdownMode.OnMainWindowClose);
        }
        catch (Exception error)
        {
            return ActivationLog.Fail("initialization", $"{error.GetType().Name}: {error.Message}");
        }
    }
}

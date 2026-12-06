using System.IO.Pipes;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Sweetch.App.Activation;

internal sealed class ActivationChannel : IDisposable
{
    private readonly string _name;
    private readonly Mutex _mutex;
    private readonly CancellationTokenSource _shutdown = new();
    private Task? _listener;

    public ActivationChannel(string? display, string? wayland)
    {
        var scope = $"{Environment.UserName}|{Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR")}|{wayland ?? display}";
        _name = "sweetch-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(scope)))[..24];
        _mutex = new Mutex(false, _name);
        try
        {
            IsPrimary = _mutex.WaitOne(0);
        }
        catch (AbandonedMutexException)
        {
            IsPrimary = true;
        }
    }

    public bool IsPrimary { get; }

    public void Send(string[] paths)
    {
        using var client = new NamedPipeClientStream(".", _name, PipeDirection.InOut, PipeOptions.CurrentUserOnly);
        client.Connect(5000);
        using var writer = new StreamWriter(client, Encoding.UTF8, leaveOpen: true);
        writer.WriteLine(JsonSerializer.Serialize(paths));
        writer.Flush();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        var reply = new byte[1];
        if (client.ReadAsync(reply, timeout.Token).AsTask().GetAwaiter().GetResult() != 1 || reply[0] != 1)
            throw new IOException("The open window did not accept the selection.");
    }

    public void Listen(Action<string[]> onSelection) =>
        _listener = Task.Run(() => ReceiveAsync(onSelection, _shutdown.Token));

    private async Task ReceiveAsync(Action<string[]> onSelection, CancellationToken stopping)
    {
        while (!stopping.IsCancellationRequested)
        {
            try
            {
                using var server = new NamedPipeServerStream(_name, PipeDirection.InOut, 1,
                    PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                await server.WaitForConnectionAsync(stopping);
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(stopping);
                timeout.CancelAfter(TimeSpan.FromSeconds(5));
                using var reader = new StreamReader(server, Encoding.UTF8, leaveOpen: true);
                var payload = await reader.ReadLineAsync(timeout.Token);
                var paths = payload is null ? [] : Selection.Parse(JsonSerializer.Deserialize<string[]>(payload) ?? []);
                if (paths.Length > 0)
                    onSelection(paths);
                await server.WriteAsync(new byte[] { paths.Length > 0 ? (byte)1 : (byte)0 }, timeout.Token);
            }
            catch (OperationCanceledException) when (stopping.IsCancellationRequested)
            {
                return;
            }
            catch (Exception error) when (error is IOException or JsonException or OperationCanceledException)
            {
                ActivationLog.Fail("receive", error.GetType().Name);
                await Task.Delay(100);
            }
        }
    }

    public void Dispose()
    {
        _shutdown.Cancel();
        _listener?.GetAwaiter().GetResult();
        _shutdown.Dispose();
        if (IsPrimary)
            _mutex.ReleaseMutex();
        _mutex.Dispose();
    }
}

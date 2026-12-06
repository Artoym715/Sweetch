namespace Sweetch.App.Activation;

internal static class ActivationLog
{
    public static void Info(string message)
    {
        var level = Environment.GetEnvironmentVariable("LOG_LEVEL")?.ToUpperInvariant();
        if (level is not ("WARN" or "ERROR"))
            Console.Error.WriteLine($"{DateTimeOffset.Now:O} INFO {message}");
    }

    public static int Fail(string stage, string reason)
    {
        Console.Error.WriteLine($"{DateTimeOffset.Now:O} ERROR stage={stage} {reason}");
        return 1;
    }
}

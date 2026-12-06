namespace Sweetch.App.Activation;

internal static class Selection
{
    public static string[] Parse(string[] args)
    {
        var offset = args.Length > 0 && args[0] == "--" ? 1 : 0;
        var paths = new List<string>();
        foreach (var argument in args.AsSpan(offset))
        {
            if (!string.IsNullOrEmpty(argument) && (File.Exists(argument) || Directory.Exists(argument)))
                paths.Add(Path.GetFullPath(argument));
        }

        if (paths.Count != args.Length - offset)
            ActivationLog.Info($"selection ignored={args.Length - offset - paths.Count}");

        return paths.ToArray();
    }
}

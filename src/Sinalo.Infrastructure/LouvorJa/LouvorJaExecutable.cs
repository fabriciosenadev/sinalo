namespace Sinalo.Infrastructure.LouvorJa;

public static class LouvorJaExecutable
{
    public const string FluteName = "Louvor JA Flute.exe";
    public const string LegacyName = "Louvor JA.exe";

    internal static string Normalize(string path) =>
        Path.GetFullPath(Environment.ExpandEnvironmentVariables(path.Trim()));

    internal static bool IsSupported(string fullPath) =>
        !fullPath.StartsWith(@"\\", StringComparison.Ordinal) &&
        (HasName(fullPath, FluteName) || HasName(fullPath, LegacyName));

    internal static string RequireExisting(string path)
    {
        var fullPath = Normalize(path);
        if (!IsSupported(fullPath) || !File.Exists(fullPath))
            throw new FileNotFoundException($"Selecione o executável instalado ({FluteName} ou {LegacyName}).");
        return fullPath;
    }

    internal static string? FindSameFolderReplacement(string savedPath)
    {
        try
        {
            if (!Path.IsPathFullyQualified(Environment.ExpandEnvironmentVariables(savedPath.Trim()))) return null;
            var oldPath = Normalize(savedPath);
            if (!IsSupported(oldPath) || !HasName(oldPath, LegacyName)) return null;
            var replacement = Path.Combine(Path.GetDirectoryName(oldPath)!, FluteName);
            if (!File.Exists(replacement)) return null;

            // File.Exists also returns false for access errors. Only confirmed absence
            // of the old name authorizes changing the user's saved choice.
            try { _ = File.GetAttributes(oldPath); }
            catch (FileNotFoundException) { return replacement; }
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        { return null; }
    }

    private static bool HasName(string path, string name) =>
        string.Equals(Path.GetFileName(path), name, StringComparison.OrdinalIgnoreCase);
}

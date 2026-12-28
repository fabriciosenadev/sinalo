using System.Text.Json;
using Sinalo.Application.Configuration;
using Sinalo.Application.Storage;

namespace Sinalo.Infrastructure;

public sealed class ClipboardSuggestionPreference(ISinaloPathService paths) : IClipboardSuggestionPreference
{
    private string FilePath => Path.Combine(paths.GetPaths().DataPath, "clipboard-suggestions.json");
    public async Task<bool> LoadAsync(CancellationToken token = default)
    {
        try
        {
            await using var stream = File.OpenRead(FilePath);
            return await JsonSerializer.DeserializeAsync<bool>(stream, cancellationToken: token);
        }
        catch (FileNotFoundException) { return false; }
        catch (DirectoryNotFoundException) { return false; }
    }
    public async Task SaveAsync(bool enabled, CancellationToken token = default)
    {
        Directory.CreateDirectory(paths.GetPaths().DataPath);
        var temporary = FilePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await File.WriteAllTextAsync(temporary, JsonSerializer.Serialize(enabled), token);
            token.ThrowIfCancellationRequested();
            File.Move(temporary, FilePath, true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
}

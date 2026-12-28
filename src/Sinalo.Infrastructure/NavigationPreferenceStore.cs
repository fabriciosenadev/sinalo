using System.Text.Json;
using Sinalo.Application.Configuration;
using Sinalo.Application.Storage;

namespace Sinalo.Infrastructure;

public sealed class NavigationPreferenceStore(ISinaloPathService paths) : INavigationPreferenceStore
{
    private readonly SemaphoreSlim _gate = new(1,1);
    private string FilePath => Path.Combine(paths.GetPaths().DataPath,"navigation-preferences.json");
    public async Task<NavigationPreferences> LoadAsync(CancellationToken token = default)
    {
        await _gate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            try
            {
                await using var stream = File.OpenRead(FilePath);
                return await JsonSerializer.DeserializeAsync<NavigationPreferences>(stream,cancellationToken:token).ConfigureAwait(false)
                    ?? throw new InvalidDataException("Preferência de navegação inválida.");
            }
            catch(FileNotFoundException) { return new(); }
            catch(DirectoryNotFoundException) { return new(); }
        }
        finally { _gate.Release(); }
    }
    public async Task SaveAsync(NavigationPreferences preferences,CancellationToken token = default)
    {
        await _gate.WaitAsync(token).ConfigureAwait(false);
        var temporary = FilePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(paths.GetPaths().DataPath);
            await File.WriteAllTextAsync(temporary,JsonSerializer.Serialize(preferences),token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            File.Move(temporary,FilePath,true);
        }
        finally
        {
            try { if(File.Exists(temporary)) File.Delete(temporary); }
            finally { _gate.Release(); }
        }
    }
}

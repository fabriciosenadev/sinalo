namespace Sinalo.Application.Configuration;

public interface IClipboardSuggestionPreference
{
    Task<bool> LoadAsync(CancellationToken token = default);
    Task SaveAsync(bool enabled, CancellationToken token = default);
}

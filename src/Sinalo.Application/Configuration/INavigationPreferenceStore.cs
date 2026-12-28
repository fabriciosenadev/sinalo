namespace Sinalo.Application.Configuration;

public sealed record NavigationPreferences(bool Programs = true, bool Categories = false,
    bool Tools = false, bool Integrations = false);

public interface INavigationPreferenceStore
{
    Task<NavigationPreferences> LoadAsync(CancellationToken token = default);
    Task SaveAsync(NavigationPreferences preferences, CancellationToken token = default);
}

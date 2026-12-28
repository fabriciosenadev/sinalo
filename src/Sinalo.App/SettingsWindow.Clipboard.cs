using Sinalo.Application.Configuration;
namespace Sinalo.App;
public partial class SettingsWindow
{
    private readonly IClipboardSuggestionPreference? _clipboardPreference;
    private bool _clipboardPreferenceLoaded;
    private async Task LoadClipboardPreferenceAsync()
    {
        if (_clipboardPreference is null) return;
        try
        {
            ClipboardSuggestionsEnabled.IsChecked = await _clipboardPreference.LoadAsync();
            _clipboardPreferenceLoaded = true;
        }
        catch (Exception)
        {
            ClipboardSuggestionsEnabled.IsEnabled = false;
            ClipboardPreferenceFeedback.Text = "Não foi possível ler a preferência. O arquivo não será substituído; confira o acesso à pasta de dados.";
        }
    }
}

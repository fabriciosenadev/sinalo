using System.Windows;
using Sinalo.App.ViewModels;
using Sinalo.Application.Configuration;
using Sinalo.Application.Synchronization;

namespace Sinalo.App;

public partial class MainWindow
{
    public IClipboardSuggestionPreference? ClipboardPreference { get; init; }
    public IClipboardTextReader ClipboardReader { get; init; } = new ClipboardTextReader();
    private readonly ClipboardVideoSuggestion _clipboardSuggestion = new();
    private bool _clipboardEnabled, _clipboardReady, _clipboardBusy, _clipboardClosed;
    private void InitializeClipboardSuggestions()
    {
        Loaded += async (_, _) =>
        {
            await ReloadClipboardPreferenceAsync();
            CheckClipboardSuggestion();
        };
        Activated += (_, _) => CheckClipboardSuggestion();
        LayoutUpdated += (_, _) =>
        {
            if (ClipboardSuggestionBanner.Visibility == Visibility.Visible && !ClipboardEligible())
                HideClipboardSuggestion();
        };
        Deactivated += (_, _) => HideClipboardSuggestion();
        Closed += (_, _) => { _clipboardClosed = true; HideClipboardSuggestion(); };
        DataContextChanged += (_, _) => HideClipboardSuggestion();
    }
    internal async Task ReloadClipboardPreferenceAsync()
    {
        _clipboardReady = false;
        HideClipboardSuggestion();
        try { _clipboardEnabled = ClipboardPreference is not null && await ClipboardPreference.LoadAsync(); }
        catch (Exception) { _clipboardEnabled = false; }
        _clipboardReady = !_clipboardClosed;
    }
    private bool ClipboardEligible() => !_clipboardClosed && _clipboardReady && _clipboardEnabled &&
        IsActive && IsEnabled && !OwnedWindows.Cast<Window>().Any(x => x.IsVisible) &&
        DataContext is HomeViewModel h && !h.IsPresentationOpen && !h.IsInspectingLinkedVideo &&
        !h.WorshipTimer.CanControlAudio && !h.WorshipTimer.IsRunning && !h.Timer.IsRunning &&
        !h.Raffle.IsAnimating && Playback?.Snapshot.IsActive != true;
    internal void CheckClipboardSuggestion()
    {
        if (_clipboardBusy) return;
        HideClipboardSuggestion();
        if (!ClipboardEligible()) return;
        try
        {
            if (_clipboardSuggestion.Offer(ClipboardReader.ReadText()))
                ClipboardSuggestionBanner.Visibility = Visibility.Visible;
        }
        catch (Exception) { HideClipboardSuggestion(); } // Never expose clipboard contents in logs.
    }
    private void HideClipboardSuggestion()
    {
        _clipboardSuggestion.Clear();
        if (ClipboardSuggestionBanner is not null) ClipboardSuggestionBanner.Visibility = Visibility.Collapsed;
    }
    private void IgnoreClipboard_Click(object sender, RoutedEventArgs e) => HideClipboardSuggestion();
    private async void DisableClipboard_Click(object sender, RoutedEventArgs e)
    {
        if (_clipboardBusy || ClipboardPreference is null) return;
        _clipboardBusy = true;
        try
        {
            await ClipboardPreference.SaveAsync(false);
            _clipboardEnabled = false;
            HideClipboardSuggestion();
        }
        catch (Exception)
        {
            if (DataContext is HomeViewModel h) h.OperationMessage = "Não foi possível salvar a desativação das sugestões. Tente novamente nas Configurações.";
        }
        finally { _clipboardBusy = false; }
    }
    private async void AcceptClipboard_Click(object sender, RoutedEventArgs e) => await AcceptClipboardSuggestionAsync();
    internal async Task AcceptClipboardSuggestionAsync()
    {
        if (_clipboardBusy || !ClipboardEligible() || DataContext is not HomeViewModel h) return;
        string? text;
        try { text = ClipboardReader.ReadText(); } catch (Exception) { HideClipboardSuggestion(); return; }
        if (!_clipboardSuggestion.Matches(text)) { HideClipboardSuggestion(); return; }
        var url = _clipboardSuggestion.PendingUrl!;
        _clipboardBusy = true;
        try
        {
            if (!await CanLeaveLibraryAsync()) return;
            // Keep this local capture: a confirmation dialog deactivates MainWindow.
            if (!string.IsNullOrWhiteSpace(h.LinkedVideoUrl) &&
                (ClipboardVideoSuggestion.VideoId(h.LinkedVideoUrl) != ClipboardVideoSuggestion.VideoId(url)) &&
                !UiDialog.Confirm(this, "Substituir o link em edição?",
                    "A consulta e a qualidade escolhida para o link anterior serão descartadas. Downloads já enfileirados não serão alterados.")) return;
            if (!ClipboardEligible() || !_clipboardEnabled) return;
            try { if (ClipboardVideoSuggestion.VideoId(ClipboardReader.ReadText()) != ClipboardVideoSuggestion.VideoId(url)) return; }
            catch (Exception) { return; }
            var oldDestination = h.SelectedLinkedVideoDestination;
            await RefreshCategoriesAsync();
            if (!ClipboardEligible() || !ReferenceEquals(DataContext, h)) return;
            try { if (ClipboardVideoSuggestion.VideoId(ClipboardReader.ReadText()) != ClipboardVideoSuggestion.VideoId(url)) return; }
            catch (Exception) { return; }
            h.SelectLinkedVideoWorkspace();
            if (ClipboardVideoSuggestion.VideoId(h.LinkedVideoUrl) != ClipboardVideoSuggestion.VideoId(url))
                h.LinkedVideoUrl = url;
            h.SelectedLinkedVideoDestination = oldDestination is null ? null : h.LinkedVideoDestinations.FirstOrDefault(x =>
                x.CategoryId == oldDestination.CategoryId && x.Source == oldDestination.Source);
        }
        finally { HideClipboardSuggestion(); _clipboardBusy = false; }
    }
}

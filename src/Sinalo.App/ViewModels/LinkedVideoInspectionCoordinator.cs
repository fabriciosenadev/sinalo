using System.ComponentModel;
using Sinalo.Application.Synchronization;

namespace Sinalo.App.ViewModels;

/// <summary>UI-thread coordinator; only the existing metadata service is called, never the download queue.</summary>
public sealed class LinkedVideoInspectionCoordinator : IDisposable
{
    private readonly HomeViewModel _home;
    private readonly ILinkedVideoService _service;
    private CancellationTokenSource? _pending;
    private bool _disposed;
    public TimeSpan Delay { get; init; } = TimeSpan.FromMilliseconds(350);
    public Task Completion { get; private set; } = Task.CompletedTask;
    public LinkedVideoInspectionCoordinator(HomeViewModel home, ILinkedVideoService service)
    {
        _home = home; _service = service;
        home.PropertyChanged += Changed;
    }
    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(HomeViewModel.LinkedVideoUrl) or nameof(HomeViewModel.IsLinkedVideoWorkspace))
            Schedule();
    }
    public void Schedule()
    {
        Cancel();
        if (_disposed || !_home.IsLinkedVideoWorkspace || _home.HasLinkedVideo ||
            ClipboardVideoSuggestion.VideoId(_home.LinkedVideoUrl) is null) return;
        Begin(immediate: false);
    }
    public Task RetryAsync()
    {
        if (_disposed || !_home.IsLinkedVideoWorkspace) return Task.CompletedTask;
        // Clicking while an automatic request is pending must not start another one.
        if (_pending is not null) return Completion;
        if (ClipboardVideoSuggestion.VideoId(_home.LinkedVideoUrl) is null)
        {
            _home.LinkedVideoStatus = "Cole um link HTTPS válido de vídeo do YouTube.";
            return Task.CompletedTask;
        }
        return Begin(immediate: true);
    }
    private Task Begin(bool immediate)
    {
        var cancellation = new CancellationTokenSource();
        _pending = cancellation;
        var url = _home.LinkedVideoUrl.Trim();
        _home.IsInspectingLinkedVideo = true;
        _home.ClearInspectedLinkedVideo();
        _home.LinkedVideoStatus = immediate ? "Consultando informações do vídeo…" : "Aguardando você terminar de colar ou digitar o link…";
        return Completion = InspectAsync(url, cancellation, immediate);
    }
    private async Task InspectAsync(string url, CancellationTokenSource cancellation, bool immediate)
    {
        bool Current() => !_disposed && ReferenceEquals(_pending, cancellation) &&
            !cancellation.IsCancellationRequested && _home.IsLinkedVideoWorkspace &&
            _home.LinkedVideoUrl.Trim() == url;
        try
        {
            if (!immediate) await Task.Delay(Delay, cancellation.Token);
            if (!Current()) return;
            _home.LinkedVideoStatus = "Consultando informações do vídeo…";
            var result = await _service.InspectAsync(url, cancellation.Token);
            if (Current()) _home.SetInspectedLinkedVideo(result);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
        catch (Exception)
        {
            if (Current()) _home.LinkedVideoStatus = "Não foi possível consultar o vídeo. Confira a conexão e o link e use Consultar novamente para tentar outra vez.";
        }
        finally
        {
            if (ReferenceEquals(_pending, cancellation))
            {
                _pending = null;
                _home.IsInspectingLinkedVideo = false;
            }
            cancellation.Dispose();
        }
    }
    private void Cancel()
    {
        var pending = _pending; _pending = null;
        pending?.Cancel();
        _home.IsInspectingLinkedVideo = false;
    }
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _home.PropertyChanged -= Changed;
        Cancel();
    }
}

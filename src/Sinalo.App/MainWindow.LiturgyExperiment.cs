#if DEBUG
using Sinalo.App.ViewModels;
using Sinalo.Application.LouvorJa;
using Sinalo.Application.Monitors;
using Sinalo.Application.Playback;

namespace Sinalo.App;

public partial class MainWindow
{
    internal LouvorJaIntegrationViewModel? LiturgyFlute => _louvorJaView?.Model;

    internal async Task<string> PlayLiturgyVideoAsync(string id)
    {
        if (Library is null || DataContext is not HomeViewModel { SelectedPlaybackScreen: { } screen } home)
            return "Selecione uma tela de saída no Sinalo.";
        if (home.WorshipTimer.CanControlAudio || home.IsPresentationOpen)
            return "Encerre o áudio do cronômetro ou a apresentação antes de reproduzir.";
        if (LiturgyFlute is { IsConnected: true } flute)
        {
            if (!flute.CanRefresh) return "Aguarde o comando em andamento no Flute.";
            await flute.RefreshCommand.ExecuteAsync(null);
            if (!flute.IsConnected || flute.State?.Type != "idle")
                return "Confirme que o Flute está conectado e sem apresentação ativa antes de reproduzir.";
        }
        var options = new PlaybackLaunchOptions(screen.ScreenNumber);
        if (MonitorService is not null)
        {
            var output = OutputSelectionResolver.Resolve(new PlaybackConfiguration(screen.ScreenNumber, screen.MonitorKey),
                await MonitorService.GetOutputsAsync());
            if (output is null) return "A tela selecionada não está disponível.";
            options = new PlaybackLaunchOptions(output);
        }
        return (await Library.PlayMediaAsync(id, options)).Message;
    }
}
#endif

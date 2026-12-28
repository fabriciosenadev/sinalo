namespace Sinalo.Application.LouvorJa;

/// <summary>Opens the configured process without requiring or calling the HTTP server.</summary>
public sealed class LouvorJaManualLauncher(ILouvorJaProcessMonitor processes)
{
    public async Task<string> OpenAsync(LouvorJaConfiguration? configuration, string songTitle, CancellationToken token = default)
    {
        if (configuration?.Enabled != true)
            return "Para abrir o Flute pelo roteiro, habilite a integração nas Configurações; ou abra o Flute manualmente.";

        var process = await processes.InspectAsync(configuration.ExecutablePath, token).ConfigureAwait(false);
        if (process.State == LouvorJaProcessState.Unknown)
            return process.Detail ?? "Não foi possível confirmar o executável do Louvor JA Flute.";

        token.ThrowIfCancellationRequested();
        if (process.State == LouvorJaProcessState.Closed)
            await processes.StartAsync(configuration.ExecutablePath, token).ConfigureAwait(false);
        var prefix = process.State == LouvorJaProcessState.Running
            ? "O Flute já está aberto."
            : "Abertura do Flute solicitada, sem conectar ao servidor.";
        return $"{prefix} Procure “{songTitle}” no Flute e inicie por lá. O Sinalo não iniciou a música nem avançou o roteiro.";
    }
}

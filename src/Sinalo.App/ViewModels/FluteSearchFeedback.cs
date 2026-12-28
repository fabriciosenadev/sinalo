namespace Sinalo.App.ViewModels;

internal static class FluteSearchFeedback
{
    public static readonly TimeSpan Delay = TimeSpan.FromMilliseconds(350);
    public const string Prompt = "Digite o nome, número do hino ou trecho da letra.";
    public const string WaitingForInput = "Aguardando você terminar de digitar…";
    public const string Searching = "Pesquisando músicas…";
    public const string Empty = "Nenhuma música encontrada. Tente outro termo ou procure diretamente no Flute.";
}

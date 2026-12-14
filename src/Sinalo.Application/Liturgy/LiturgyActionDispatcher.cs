namespace Sinalo.Application.Liturgy;

public sealed record LiturgyActionResult(bool Started,string Message);

/// <summary>Routes only explicit operator actions; it never advances or starts the next item.</summary>
public sealed class LiturgyActionDispatcher(
    Func<string,Task<LiturgyActionResult>> video,
    Func<int,string,Task<LiturgyActionResult>> song,
    Func<LiturgyItem,Task<LiturgyActionResult>> tool)
{
    private int _busy;
    public async Task<LiturgyActionResult> ExecuteAsync(LiturgyItem item)
    {
        if(Interlocked.CompareExchange(ref _busy,1,0)!=0)return new(false,"Aguarde a ação em andamento.");
        try
        {
            return item.Kind switch
            {
                LiturgyKind.Video when item.LibraryId is {Length:>0} id=>await video(id),
                LiturgyKind.Song when item.SongId is >0=>await song(item.SongId.Value,item.SongName??item.Title),
                LiturgyKind.Song=>new(false,"Música sem vínculo remoto. Use Abrir Flute para operação manual."),
                LiturgyKind.Timer or LiturgyKind.WorshipTimer or LiturgyKind.Raffle=>await tool(item),
                LiturgyKind.Note or LiturgyKind.Separator=>new(false,"Item informativo; marque como atual sem iniciar apresentação."),
                _=>new(false,"Vincule a mídia antes de reproduzir. Referências não suportadas não são executadas.")
            };
        }
        finally {Volatile.Write(ref _busy,0);}
    }
}

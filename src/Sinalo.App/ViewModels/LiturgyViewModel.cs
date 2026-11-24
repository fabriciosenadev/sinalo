using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Sinalo.Application.Liturgy;
using Sinalo.Application.LouvorJa;
using Sinalo.Domain;

namespace Sinalo.App.ViewModels;

public sealed partial class LiturgyViewModel(ILiturgyStore store) : ObservableObject
{
    private JaLiturgy _document = new([]);
    private LiturgyItem? _draft;
    private bool _loaded;
    private bool _readOnly;
    private long _revision;
    public Func<Task<IReadOnlyList<LibraryMedia>>>? ReadLibrary { get; set; }
    public Func<string,Task<IReadOnlyList<LouvorJaSong>>>? SearchSongs { get; set; }
    public Func<LiturgyItem,Task<string>>? Execute { get; set; }
    public Func<LibraryEditDecision>? ConfirmPending { get; set; }
    public ObservableCollection<LiturgyItem> Items { get; } = [];
    public ObservableCollection<LibraryMedia> Videos { get; } = [];
    public ObservableCollection<LouvorJaSong> Songs { get; } = [];
    public IReadOnlyList<string> Days => LiturgyEditor.DayNames;
    public IReadOnlyList<LiturgyKindOption> Kinds { get; } = [new(LiturgyKind.Video,"Vídeo da Biblioteca"),new(LiturgyKind.Song,"Música no Flute"),new(LiturgyKind.Note,"Anotação"),new(LiturgyKind.Separator,"Separador"),new(LiturgyKind.Timer,"Cronômetro"),new(LiturgyKind.WorshipTimer,"Cronômetro de Culto"),new(LiturgyKind.Raffle,"Sorteio")];
    public IReadOnlyList<LiturgyKindOption> EditKinds=>_draft?.Kind==LiturgyKind.Other?[..Kinds,new(LiturgyKind.Other,"Referência importada (não executável)")]:Kinds;
    [ObservableProperty] private string day = "Sábado";
    [ObservableProperty] private LiturgyItem? selected;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool isEditing;
    [ObservableProperty] private string message = "Importe um .ja ou crie um novo roteiro.";
    [ObservableProperty] private string title = "";
    [ObservableProperty] private string observation = "";
    [ObservableProperty] private LiturgyKindOption? selectedKind;
    [ObservableProperty] private LibraryMedia? selectedVideo;
    [ObservableProperty] private LouvorJaSong? selectedSong;
    [ObservableProperty] private string query = "";
    [ObservableProperty] private bool countDown = true;
    [ObservableProperty] private string minutes = "5";
    [ObservableProperty] private string displayFormat = "hh:mm:ss";
    [ObservableProperty] private bool useTargetTime;
    [ObservableProperty] private string targetTime = "12:00";
    [ObservableProperty] private bool stopAtZero = true;
    [ObservableProperty] private bool opening = true;
    [ObservableProperty] private bool fiveMinutes = true;
    [ObservableProperty] private bool oneMinute = true;
    [ObservableProperty] private int volume = 70;
    [ObservableProperty] private string animationSeconds = "3";
    [ObservableProperty] private string? currentId;
    public bool CanWrite => !IsBusy && !_readOnly;
    public bool CanChooseKind => IsEditing && _draft is null;
    public bool HasPendingChanges => IsEditing;
    public bool IsVideo => SelectedKind?.Kind == LiturgyKind.Video;
    public bool IsSong => SelectedKind?.Kind == LiturgyKind.Song;
    public bool IsTool => SelectedKind?.Kind is LiturgyKind.Timer or LiturgyKind.WorshipTimer or LiturgyKind.Raffle;
    public bool IsTimer => SelectedKind?.Kind==LiturgyKind.Timer;
    public bool IsWorship => SelectedKind?.Kind==LiturgyKind.WorshipTimer;
    public bool IsRaffle => SelectedKind?.Kind==LiturgyKind.Raffle;
    public IReadOnlyList<string> Formats { get; } = ["hh:mm", "hh:mm:ss", "hh:mm:ss.zzz", "nn:ss", "nn:ss.zzz"];
    public string CurrentLabel => _document.Days.SelectMany(d=>d.Items).FirstOrDefault(i=>i.Id==CurrentId)?.Title ?? "Nenhum item marcado";
    public string NextLabel { get { var list=_document.Days.FirstOrDefault(d=>d.Items.Any(i=>i.Id==CurrentId))?.Items; var index=list?.FindIndex(i=>i.Id==CurrentId)??-1;return index<0?"Marque um item atual":index+1<list!.Count?list[index+1].Title:"Fim do dia"; } }
    partial void OnCurrentIdChanged(string? value) { OnPropertyChanged(nameof(CurrentLabel)); OnPropertyChanged(nameof(NextLabel)); }
    partial void OnIsBusyChanged(bool value)=>OnPropertyChanged(nameof(CanWrite));
    partial void OnIsEditingChanged(bool value) { OnPropertyChanged(nameof(CanChooseKind)); OnPropertyChanged(nameof(HasPendingChanges)); }
    partial void OnSelectedKindChanged(LiturgyKindOption? value) { foreach(var name in new[]{nameof(IsVideo),nameof(IsSong),nameof(IsTool),nameof(IsTimer),nameof(IsWorship),nameof(IsRaffle)}) OnPropertyChanged(name); }
    partial void OnSelectedVideoChanged(LibraryMedia? value) {if(value is not null&&string.IsNullOrWhiteSpace(Title))Title=value.Name;}
    partial void OnSelectedSongChanged(LouvorJaSong? value) {if(value is not null&&string.IsNullOrWhiteSpace(Title))Title=value.Name;}
    public void SelectDay(string day) { Day=day; Selected=null; Refresh(); _revision++; Songs.Clear(); }
    public void SelectItem(LiturgyItem? item) { Selected=item; _revision++; Songs.Clear(); }
    public async Task RunAsync(Func<Task> operation)
    {
        if(IsBusy)return; IsBusy=true;
        try { await operation(); }
        catch(Exception error) { Message="Não foi possível concluir: "+error.Message; }
        finally { IsBusy=false; }
    }
    public Task LoadAsync()=>RunAsync(async()=>
    {
        if(_loaded)return;
        try { _document=await store.LoadAsync()??new([]); _loaded=true; _readOnly=false; Refresh(); Message="Liturgia carregada. Nada foi iniciado automaticamente."; }
        catch { _readOnly=true; OnPropertyChanged(nameof(CanWrite)); throw; }
    });
    private void Refresh(string? selection=null)
    {
        Items.Clear(); foreach(var item in _document.Days.FirstOrDefault(d=>d.Name==Day)?.Items??[])Items.Add(item);
        Selected=Items.FirstOrDefault(i=>i.Id==(selection??Selected?.Id));
        OnPropertyChanged(nameof(CurrentLabel)); OnPropertyChanged(nameof(NextLabel));
    }
    private async Task CommitAsync(JaLiturgy document,string? selection=null)
    {
        if(_readOnly)throw new InvalidOperationException("Roteiro protegido por falha de leitura. Preserve o arquivo e tente recarregar.");
        await store.SaveAsync(document); _document=document; _loaded=true; _revision++; Refresh(selection); Message="Liturgia salva neste perfil.";
    }
    public Task ImportAsync(string path,Func<bool> confirm)=>RunAsync(async()=>
    {
        var value=await store.ImportAsync(path);
        if(_document.Days.Any(d=>d.Items.Count>0)&&!confirm())return;
        await CommitAsync(value); CurrentId=null; CancelEdit();
    });
    public Task NewAsync(Func<bool> confirm)=>RunAsync(async()=> { if(_document.Days.Any(d=>d.Items.Count>0)&&!confirm())return; await CommitAsync(new([])); CurrentId=null; CancelEdit(); });
    public void BeginEdit(bool create)
    {
        if(!CanWrite || IsEditing)return;
        _draft=create?null:Selected;
        if(!create&&_draft is null)return;
        OnPropertyChanged(nameof(EditKinds));
        Title=_draft?.Title??""; Observation=_draft?.Observation??"";
        SelectedKind=EditKinds.FirstOrDefault(x=>x.Kind==_draft?.Kind)??Kinds[0];
        SelectedVideo=null;SelectedSong=null; Videos.Clear(); Songs.Clear();Query=_draft?.SongName??"";
        var p=_draft?.Preset??new(); CountDown=p.CountDown;Minutes=p.Minutes.ToString();DisplayFormat=p.Format;UseTargetTime=p.UseTargetTime;TargetTime=p.TargetTime;StopAtZero=p.StopAtZero;Opening=p.Opening;FiveMinutes=p.FiveMinutes;OneMinute=p.OneMinute;Volume=p.Volume;AnimationSeconds=p.AnimationSeconds.ToString();
        IsEditing=true; OnPropertyChanged(nameof(CanChooseKind));
    }
    public void CancelEdit() { IsEditing=false;_draft=null;Songs.Clear();Videos.Clear();_revision++; }
    public async Task<bool> ResolvePendingAsync()
    {
        if(!IsEditing)return true;
        var choice=ConfirmPending?.Invoke()??LibraryEditDecision.Cancel;
        if(choice==LibraryEditDecision.Cancel)return false;
        if(choice==LibraryEditDecision.Discard){CancelEdit();return true;}
        await SaveEditAsync();return !IsEditing;
    }
    public Task SaveEditAsync()=>RunAsync(async()=>
    {
        if(!IsEditing||SelectedKind is null)return;
        if(!int.TryParse(Minutes,out var mins)||!int.TryParse(AnimationSeconds,out var seconds))throw new FormatException("Informe minutos e duração da animação em números inteiros.");
        var kind=_draft?.Kind??SelectedKind.Kind;
        var item=(_draft??new(Title.Trim(),"",kind)) with {Title=Title.Trim(),Observation=Observation, Preset=new(CountDown,mins,DisplayFormat,UseTargetTime,TargetTime,StopAtZero,Opening,FiveMinutes,OneMinute,Volume,seconds)};
        if(kind==LiturgyKind.Video&&SelectedVideo is {} video)item=item with {LibraryId=video.Id};
        if(kind==LiturgyKind.Song&&SelectedSong is {} song)item=item with {SongId=song.Id,SongName=song.Name};
        if(kind==LiturgyKind.Video&&item.LibraryId is null)throw new FormatException("Selecione um vídeo da Biblioteca.");
        if(kind==LiturgyKind.Song&&item.SongId is null)throw new FormatException("Busque e confirme uma música no Flute.");
        if(kind==LiturgyKind.Note&&string.IsNullOrWhiteSpace(Observation)&&string.IsNullOrWhiteSpace(item.Detail))throw new FormatException("Informe o texto da anotação.");
        await CommitAsync(LiturgyEditor.Put(_document,Day,item,Selected?.Id),item.Id);CancelEdit();
    });
    public Task LoadVideosAsync()=>RunAsync(async()=> { var list=ReadLibrary is null?[]:await ReadLibrary();Videos.Clear();foreach(var video in list)Videos.Add(video);Message="Selecione um vídeo e confirme em Salvar. Vínculos não fixam arquivos contra limpeza."; });
    public Task SearchAsync()=>RunAsync(async()=>
    {
        Songs.Clear();if(string.IsNullOrWhiteSpace(Query))throw new InvalidOperationException("Informe o nome ou número da música.");
        var revision=_revision;var list=SearchSongs is null?throw new InvalidOperationException("Habilite e conecte o Louvor JA Flute."):await SearchSongs(Query);
        if(revision!=_revision)return;foreach(var song in list)Songs.Add(song);Message=$"{list.Count} música(s). Selecione e confirme em Salvar.";
    });
    public Task MoveAsync(int offset)=>RunAsync(async()=> {if(Selected is not null&&!IsEditing)await CommitAsync(LiturgyEditor.RemoveOrMove(_document,Selected.Id,offset),Selected.Id);});
    public Task RemoveAsync(Func<bool> confirm)=>RunAsync(async()=> {if(Selected is not null&&!IsEditing&&confirm())await CommitAsync(LiturgyEditor.RemoveOrMove(_document,Selected.Id,null));});
    public void MarkCurrent() {if(Selected is not null)CurrentId=Selected.Id;}
    public LiturgyItem? FindOccurrence(string id)=>_document.Days.SelectMany(d=>d.Items).FirstOrDefault(x=>x.Id==id);
    public void Advance(int offset) {var list=_document.Days.FirstOrDefault(d=>d.Items.Any(i=>i.Id==CurrentId))?.Items;var index=list?.FindIndex(i=>i.Id==CurrentId)??-1; if(list is not null&&index+offset>=0&&index+offset<list.Count)CurrentId=list[index+offset].Id;}
    public Task ExecuteAsync()=>RunAsync(async()=> { if(Selected is not {} item||Execute is null)return; Message=await Execute(item); });
}
public sealed record LiturgyKindOption(LiturgyKind Kind,string Label) {public override string ToString()=>Label;}

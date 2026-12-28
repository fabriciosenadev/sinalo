using System.IO;
using System.Text.Json;
using Sinalo.Application.Liturgy;
using Sinalo.Application.LouvorJa;
using Sinalo.Infrastructure;
using Sinalo.App.ViewModels;

namespace Sinalo.Tests.Integration;

public sealed class LiturgyOfficialTests
{
    [Theory]
    [InlineData(0,false)][InlineData(1,true)][InlineData(2,true)][InlineData(3,false)][InlineData(4,false)][InlineData(5,false)][InlineData(6,false)][InlineData(7,false)]
    public async Task DispatcherNeverAutomaticallyStartsToolsOrInformationalItems(int kind,bool starts)
    {
        var calls=0;var dispatcher=new LiturgyActionDispatcher(_=>{calls++;return Task.FromResult(new LiturgyActionResult(true,"video"));},(_,_)=>{calls++;return Task.FromResult(new LiturgyActionResult(true,"song"));},_=>{calls++;return Task.FromResult(new LiturgyActionResult(false,"controls only"));});
        var result=await dispatcher.ExecuteAsync(new("Item","",(LiturgyKind)kind,"v",1,"Hino"));Assert.Equal(starts,result.Started);Assert.Equal(kind is 0 or 3 or 4?0:1,calls);
    }
    [Fact]
    public async Task DispatcherRejectsMissingBindingsAndConcurrentRequests()
    {
        var finish=new TaskCompletionSource<LiturgyActionResult>();var dispatcher=new LiturgyActionDispatcher(_=>finish.Task,(_,_)=>finish.Task,_=>finish.Task);
        Assert.False((await dispatcher.ExecuteAsync(new("Missing","",LiturgyKind.Video))).Started);
        Assert.Contains("operação manual",(await dispatcher.ExecuteAsync(new("Hino","",LiturgyKind.Song))).Message);
        var first=dispatcher.ExecuteAsync(new("Video","",LiturgyKind.Video,"id"));Assert.False((await dispatcher.ExecuteAsync(new("Outra","",LiturgyKind.Video,"id2"))).Started);
        finish.SetResult(new(true,"OK"));Assert.True((await first).Started);
    }
    private sealed class Fixture : IDisposable
    {
        public readonly string Root=Directory.CreateTempSubdirectory("sinalo-liturgia-").FullName;
        public string File=>Path.Combine(Root,"liturgia.json");
        public string Legacy=>Path.Combine(Root,"liturgia-experimento.json");
        public LocalLiturgyStore Store=>new(File,Legacy);
        public void Dispose()=>Directory.Delete(Root,true);
    }
    [Fact]
    public void LongImportedFieldIsRejectedWithoutSilentTruncation()
    {
        Assert.Throws<FormatException>(()=>JaLiturgyParser.Parse("[Geral]\n7=a\n[a]\nitem="+new string('a',2049)));
    }
    [Fact]
    public async Task MigratesOncePreservingIdentityOrderAndLegacy_ThenBacksUp()
    {
        using var f=new Fixture();
        var old=new JaLiturgy([new("Sábado",[new("Vídeo","",LiturgyKind.Video,"v1"),new("Música","",LiturgyKind.Song,SongId:15,SongName:"Hino")])]);
        var bytes=JsonSerializer.SerializeToUtf8Bytes(old);await File.WriteAllBytesAsync(f.Legacy,bytes);
        var value=await f.Store.LoadAsync();Assert.NotNull(value);Assert.Equal("v1",value.Days[0].Items[0].LibraryId);
        Assert.Equal(15,value.Days[0].Items[1].SongId);Assert.Equal(bytes,await File.ReadAllBytesAsync(f.Legacy));
        var again=await f.Store.LoadAsync();Assert.Equal(value.Id,again!.Id);Assert.Equal(value.Days[0].Items[0].Id,again.Days[0].Items[0].Id);
        var next=LiturgyEditor.RemoveOrMove(value,value.Days[0].Items[0].Id,1);await f.Store.SaveAsync(next);
        Assert.True(File.Exists(f.File+".bak"));Assert.Equal("Música",(await f.Store.LoadAsync())!.Days[0].Items[0].Title);
        Assert.Empty(Directory.GetFiles(f.Root,"*.tmp"));
    }
    [Theory]
    [InlineData("{}")][InlineData("null")][InlineData("corrompido")][InlineData("{\"SchemaVersion\":100}")]
    [InlineData("{\"SchemaVersion\":1,\"Liturgy\":{\"Days\":[]}}")]
    public async Task InvalidDefinitiveNeverFallsBackOrGetsOverwritten(string content)
    {
        using var f=new Fixture();await File.WriteAllTextAsync(f.File,content);await File.WriteAllTextAsync(f.Legacy,JsonSerializer.Serialize(new JaLiturgy([])));
        await Assert.ThrowsAnyAsync<Exception>(()=>f.Store.LoadAsync());await Assert.ThrowsAnyAsync<Exception>(()=>f.Store.SaveAsync(new([])));
        Assert.Equal(content,await File.ReadAllTextAsync(f.File));
    }
    [Fact]
    public async Task EmptyAndCancelledStoreAndSafeImport()
    {
        using var f=new Fixture();Assert.Null(await f.Store.LoadAsync());
        var source=Path.Combine(f.Root,"culto.ja");const string ini="[Geral]\n7=x\n[x]\ntipo=musica\nitem=Hino\nmusica=123";
        await File.WriteAllTextAsync(source,ini);var value=await f.Store.ImportAsync(source);Assert.Null(value.Days[0].Items[0].SongId);Assert.Equal(ini,await File.ReadAllTextAsync(source));
        using var c=new CancellationTokenSource();c.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>f.Store.SaveAsync(value,c.Token));Assert.False(File.Exists(f.File));
        await File.WriteAllBytesAsync(f.File,new byte[1048577]);await Assert.ThrowsAsync<InvalidDataException>(()=>f.Store.LoadAsync());
    }
    [Fact]
    public void EditingOnlyChangesOccurrencesAndPreservesOtherDays()
    {
        var one=new LiturgyItem("Uma","",LiturgyKind.Video,"same");var two=new LiturgyItem("Duas","",LiturgyKind.Video,"same");
        var doc=LiturgyEditor.Put(new([]),"Sábado",one);doc=LiturgyEditor.Put(doc,"Sábado",two,one.Id);doc=LiturgyEditor.Put(doc,"Domingo",new("Nota","Texto",LiturgyKind.Note));
        doc=LiturgyEditor.Put(doc,"Sábado",one with {Title="Novo"});Assert.Equal(one.Id,doc.Days[1].Items[0].Id);
        doc=LiturgyEditor.RemoveOrMove(doc,one.Id,1);Assert.Equal(two.Id,doc.Days[1].Items[0].Id);
        doc=LiturgyEditor.RemoveOrMove(doc,one.Id,null);Assert.Single(doc.Days[1].Items);Assert.Equal("same",doc.Days[1].Items[0].LibraryId);
        Assert.Equal("Uma",one.Title);Assert.Equal(2,doc.Days.Count);
    }
    [Theory]
    [InlineData(0)][InlineData(1)][InlineData(2)][InlineData(3)][InlineData(4)][InlineData(5)][InlineData(6)][InlineData(7)]
    public void AllKindsValidateAndHaveExplicitLabels(int kind)
    {
        var item=new LiturgyItem("Item","",(LiturgyKind)kind);LiturgyEditor.Validate(new([new("Sábado",[item])]));Assert.NotEmpty(item.KindLabel);Assert.NotEmpty(item.Availability);
        var bound=item with {LibraryId="v",SongId=1};Assert.NotEmpty(bound.Availability);
    }
    [Fact]
    public void RejectsBadStructureAndPresets()
    {
        var item=new LiturgyItem("Um","",LiturgyKind.Note);
        foreach(var invalid in new[]{item with {Title=""},item with {Detail=new string('a',2049)},item with {Kind=(LiturgyKind)999},item with {SongId=0},item with {Preset=new(Minutes:0)},item with {Preset=new(Volume:101)},item with {Preset=new(TargetTime:"errado")},item with {Preset=new(Format:"x")},item with {Preset=new(AnimationSeconds:0)}})
            Assert.Throws<FormatException>(()=>LiturgyEditor.Validate(new([new("Sábado",[invalid])])));
        Assert.Throws<FormatException>(()=>LiturgyEditor.Validate(new([new("Outro",[item])])));
        Assert.Throws<FormatException>(()=>LiturgyEditor.Validate(new([new("Sábado",[item,item])])));
    }
    [Fact]
    public async Task EditorFlowRestoresAndNeverExecutesOnSelectionOrAdvance()
    {
        using var f=new Fixture();var vm=new LiturgyViewModel(f.Store);await vm.LoadAsync();
        var executions=0;vm.Execute=_=>{executions++;return Task.FromResult("OK");};
        foreach(var kind in new[]{LiturgyKind.Note,LiturgyKind.Separator,LiturgyKind.Timer,LiturgyKind.WorshipTimer,LiturgyKind.Raffle})
        {
            vm.BeginEdit(true);vm.SelectedKind=vm.Kinds.Single(x=>x.Kind==kind);vm.Title=kind.ToString();vm.Observation="Texto";await vm.SaveEditAsync();Assert.False(vm.IsEditing);
        }
        Assert.Equal(5,vm.Items.Count);vm.MarkCurrent();vm.Advance(-1);Assert.Equal(0,executions);await vm.ExecuteAsync();Assert.Equal(1,executions);
        vm.SelectItem(vm.Items[0]);vm.BeginEdit(false);vm.Title="Alterado";vm.ConfirmPending=()=>LibraryEditDecision.Cancel;Assert.False(await vm.ResolvePendingAsync());
        vm.ConfirmPending=()=>LibraryEditDecision.Save;Assert.True(await vm.ResolvePendingAsync());Assert.Equal("Alterado",vm.Items[0].Title);
        vm.BeginEdit(false);vm.ConfirmPending=()=>LibraryEditDecision.Discard;Assert.True(await vm.ResolvePendingAsync());
        await vm.MoveAsync(1);await vm.RemoveAsync(()=>false);Assert.Equal(5,vm.Items.Count);await vm.RemoveAsync(()=>true);Assert.Equal(4,vm.Items.Count);
        var restored=new LiturgyViewModel(f.Store);await restored.LoadAsync();Assert.Equal(4,restored.Items.Count);Assert.Null(restored.CurrentId);
        restored.SelectDay("Segunda");Assert.Empty(restored.Items);restored.BeginEdit(true);restored.SelectedKind=restored.Kinds.Single(x=>x.Kind==LiturgyKind.Note);restored.Title="Dia vazio";restored.Observation="texto";await restored.SaveEditAsync();Assert.Single(restored.Items);
    }
    [Fact]
    public async Task EditorFailuresKeepDraftAndPreviousDocument()
    {
        using var f=new Fixture();var vm=new LiturgyViewModel(f.Store);await vm.LoadAsync();
        vm.BeginEdit(true);vm.Title="Sem vínculo";await vm.SaveEditAsync();Assert.True(vm.IsEditing);Assert.Empty(vm.Items);
        vm.SelectedKind=vm.Kinds.Single(x=>x.Kind==LiturgyKind.Song);vm.Title="";await vm.SaveEditAsync();Assert.True(vm.IsEditing);
        vm.Title="Nota";
        vm.SelectedKind=vm.Kinds.Single(x=>x.Kind==LiturgyKind.Note);vm.Observation="";await vm.SaveEditAsync();Assert.True(vm.IsEditing);
        vm.Observation="texto";vm.Minutes="inválido";await vm.SaveEditAsync();Assert.True(vm.IsEditing);vm.CancelEdit();Assert.False(vm.IsEditing);
        await File.WriteAllTextAsync(f.File,"inválido");var protectedVm=new LiturgyViewModel(f.Store);await protectedVm.LoadAsync();Assert.False(protectedVm.CanWrite);
    }
    [Fact]
    public async Task NewImportAndSearchRespectCancellationAndRevision()
    {
        using var f=new Fixture();var vm=new LiturgyViewModel(f.Store);await vm.LoadAsync();
        var source=Path.Combine(f.Root,"x.ja");await File.WriteAllTextAsync(source,"[Geral]\n7=a\n[a]\ntipo=musica\nitem=Hino");await vm.ImportAsync(source,()=>true);var id=vm.Items[0].Id;
        await vm.ImportAsync(source,()=>false);Assert.Equal(id,vm.Items[0].Id);await vm.NewAsync(()=>false);Assert.Single(vm.Items);await vm.NewAsync(()=>true);Assert.Empty(vm.Items);
        await vm.LoadVideosAsync();Assert.Empty(vm.Videos);
        vm.BeginEdit(true);vm.SelectedKind=vm.Kinds.Single(x=>x.Kind==LiturgyKind.Song);
        Assert.Contains("Flute",vm.SearchStatus);Assert.False(vm.SearchCommand.CanExecute(null));
        var result=new TaskCompletionSource<IReadOnlyList<Sinalo.Application.LouvorJa.LouvorJaSong>>(TaskCreationOptions.RunContinuationsAsynchronously);
        vm.SearchSongs=(_,_)=>result.Task;vm.UpdateSongSearchAvailability(true,true);vm.Query="Hino";
        var task=vm.SearchCommand.ExecuteAsync(null);vm.SelectDay("Domingo");result.SetResult([new(1,"Antigo","",false)]);await task;Assert.Empty(vm.Songs);
    }

    [Fact]
    public async Task LatestSearchWinsAndOnlyExplicitLinkIsSavedWithoutPlayback()
    {
        using var f=new Fixture();
        var vm=new LiturgyViewModel(f.Store){SearchDelay=TimeSpan.FromSeconds(20)};
        var old=new TaskCompletionSource<IReadOnlyList<Sinalo.Application.LouvorJa.LouvorJaSong>>(TaskCreationOptions.RunContinuationsAsynchronously);
        Sinalo.Application.LouvorJa.LouvorJaSong correct=new(2,"Hino correto","Autor",false);
        var executions=0;vm.Execute=_=>{executions++;return Task.FromResult("");};
        vm.SearchSongs=(query,_)=>query=="antigo"?old.Task:Task.FromResult<IReadOnlyList<Sinalo.Application.LouvorJa.LouvorJaSong>>([correct]);
        vm.UpdateSongSearchAvailability(true,true);
        vm.BeginEdit(true);vm.SelectedKind=vm.Kinds.Single(x=>x.Kind==LiturgyKind.Song);
        vm.Query="antigo";var oldRequest=vm.SearchCommand.ExecuteAsync(null);
        vm.Query="novo";await vm.SearchCommand.ExecuteAsync(null);
        old.SetResult([new(1,"Hino antigo","",false)]);await oldRequest;
        Assert.Equal(correct,Assert.Single(vm.Songs));
        vm.SelectedSong=correct;await vm.SaveEditAsync();Assert.True(vm.IsEditing);Assert.Empty(vm.Items);
        vm.OpenResultCommand.Execute(correct);Assert.Contains(correct.Name,vm.SongLinkStatus);
        vm.Query="";Assert.Empty(vm.Songs);
        await vm.SaveEditAsync();
        Assert.Equal(correct.Id,Assert.Single(vm.Items).SongId);
        Assert.Equal(0,executions);
    }

    [Fact]
    public async Task ManualSongWithoutLinkPersists_AndManualActionNeverChangesAnExistingBindingOrCurrentItem()
    {
        using var f=new Fixture();
        var linked=new LiturgyItem("Hino vinculado","",LiturgyKind.Song,SongId:305,SongName:"Castelo Forte");
        await f.Store.SaveAsync(new([new("Sábado",[linked])]));
        var vm=new LiturgyViewModel(f.Store);
        var played=0;
        var manual=new List<LiturgyItem>();
        vm.Execute=_=>{played++;return Task.FromResult("reprodução");};
        vm.OpenFluteManually=item=>{manual.Add(item);return Task.FromResult("Operação manual");};
        await vm.LoadAsync();
        vm.SelectItem(linked);
        vm.MarkCurrent();
        await vm.OpenFluteManuallyAsync();
        vm.BeginEdit(false);
        vm.Observation="Abrir manualmente, se necessário";
        await vm.SaveEditAsync();
        vm.BeginEdit(true);
        vm.SelectedKind=vm.Kinds.Single(x=>x.Kind==LiturgyKind.Song);
        vm.Title="Hino manual";
        await vm.SaveEditAsync();
        Assert.False(vm.IsEditing);
        Assert.False(vm.CanExecuteSelected);
        await vm.ExecuteAsync();
        await vm.OpenFluteManuallyAsync();
        Assert.Equal(linked.Id,vm.CurrentId);
        Assert.Equal(0,played);
        Assert.Equal(2,manual.Count);
        Assert.Null(manual[1].SongId);

        var restored=new LiturgyViewModel(f.Store);
        await restored.LoadAsync();
        Assert.Collection(restored.Items, first=>
        {
            Assert.Equal(linked.Id,first.Id);
            Assert.Equal(305,first.SongId);
            Assert.Equal("Castelo Forte",first.SongName);
        }, second=>
        {
            Assert.Equal("Hino manual",second.Title);
            Assert.Null(second.SongId);
        });
    }

    [Fact]
    public void UnknownOutputAsksEachTimeButNeverOverridesKnownPresentation()
    {
        var prompts=0;
        bool Confirm(){prompts++;return prompts==1;}
        Assert.Null(LiturgyFluteOutputGuard.Check(null,Confirm));
        Assert.NotNull(LiturgyFluteOutputGuard.Check(null,Confirm));
        Assert.NotNull(LiturgyFluteOutputGuard.Check(null));
        Assert.NotNull(LiturgyFluteOutputGuard.Check(new("media","Hino","",0,2,false,null),Confirm));
        Assert.Null(LiturgyFluteOutputGuard.Check(new("idle","","",0,0,true,null),Confirm));
        Assert.Equal(2,prompts);
    }
}

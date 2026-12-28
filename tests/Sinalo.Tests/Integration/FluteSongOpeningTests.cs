using Sinalo.App.ViewModels;
using Sinalo.Application.LouvorJa;

namespace Sinalo.Tests.Integration;

public sealed class FluteSongOpeningTests
{
    private sealed class Client : ILouvorJaClient
    {
        public readonly LouvorJaSong[] Songs=[new(10,"Primeira","Autor",true),new(20,"Segunda","Autor",true),new(30,"Sem instrumental","Autor",false)];
        public readonly List<(int Id,LouvorJaMode Mode)> Opened=[];
        public LouvorJaState State=new("idle","","",0,0,true,0);
        public TaskCompletionSource? Waiting;
        public bool FailOpen;
        public Task ConnectAsync(CancellationToken token=default)=>Task.CompletedTask;
        public Task<IReadOnlyList<LouvorJaSong>> SearchAsync(string query,CancellationToken token=default)=>Task.FromResult<IReadOnlyList<LouvorJaSong>>(Songs);
        public async Task<LouvorJaState> GetStateAsync(CancellationToken token=default){if(Waiting is {} wait)await wait.Task.WaitAsync(token);return State;}
        public Task OpenAsync(int id,LouvorJaMode mode,CancellationToken token=default)
        {
            if(FailOpen)throw new InvalidOperationException("Falha de teste");
            Opened.Add((id,mode));State=new("media",Songs.Single(s=>s.Id==id).Name,"Letra",0,2,mode==LouvorJaMode.Silent,50);return Task.CompletedTask;
        }
        public Task SendAsync(LouvorJaCommand command,int volume=50,CancellationToken token=default)=>Task.CompletedTask;
    }
    private static async Task<LouvorJaIntegrationViewModel> Model(Client client)
    {
        var vm=new LouvorJaIntegrationViewModel(client,_=>{},()=>{});
        await vm.ConnectCommand.ExecuteAsync(null);await vm.SearchCommand.ExecuteAsync(null);return vm;
    }
    [Theory]
    [InlineData(LouvorJaMode.Sung)][InlineData(LouvorJaMode.Instrumental)][InlineData(LouvorJaMode.Silent)]
    public async Task ResultActionUsesClickedIdentityAndChosenModeWithoutTransferringFile(LouvorJaMode mode)
    {
        var client=new Client();using var vm=await Model(client);vm.SelectedMode=vm.Modes.Single(x=>x.Mode==mode);vm.SelectedSong=client.Songs[0];
        Assert.Empty(client.Opened);Assert.True(vm.OpenResultCommand.CanExecute(client.Songs[1]));
        await vm.OpenResultCommand.ExecuteAsync(client.Songs[1]);
        Assert.Equal((20,mode),Assert.Single(client.Opened));Assert.Equal(20,vm.SelectedSong!.Id);Assert.Equal("Segunda",vm.State!.Title);Assert.False(vm.IsOpeningSong);
    }
    [Fact]
    public async Task RepeatedActionDuringInitialStateReadCannotOpenTwice()
    {
        var client=new Client();using var vm=await Model(client);client.Waiting=new();
        var first=vm.OpenSongAsync(client.Songs[0],LouvorJaMode.Sung);
        Assert.True(vm.IsOpeningSong);Assert.False(vm.OpenResultCommand.CanExecute(client.Songs[1]));Assert.False(vm.CanEditSearch);
        await vm.OpenSongAsync(client.Songs[1],LouvorJaMode.Sung);client.Waiting.SetResult();await first;
        Assert.Equal(10,Assert.Single(client.Opened).Id);Assert.False(vm.IsOpeningSong);
    }
    [Fact]
    public async Task UnsupportedModeAndCancelledReplacementDoNotSendOpening()
    {
        var client=new Client();using var vm=await Model(client);vm.SelectedMode=vm.Modes.Single(x=>x.Mode==LouvorJaMode.Instrumental);
        Assert.False(vm.OpenResultCommand.CanExecute(client.Songs[2]));await vm.OpenResultCommand.ExecuteAsync(client.Songs[2]);Assert.Empty(client.Opened);
        vm.SelectedMode=vm.Modes[0];await vm.OpenResultCommand.ExecuteAsync(client.Songs[0]);
        vm.ConfirmReplacement=(_,_)=>false;await vm.OpenResultCommand.ExecuteAsync(client.Songs[1]);
        Assert.Single(client.Opened);Assert.Equal("Primeira",vm.State!.Title);Assert.Contains("cancelada",vm.Message);Assert.False(vm.IsOpeningSong);
    }
    [Fact]
    public async Task FailureReleasesOpeningGuardAndDoesNotClaimSuccess()
    {
        var client=new Client();using var vm=await Model(client);client.FailOpen=true;
        await vm.OpenResultCommand.ExecuteAsync(client.Songs[0]);Assert.Empty(client.Opened);Assert.False(vm.IsOpeningSong);Assert.Contains("Não foi possível",vm.Message);
        client.FailOpen=false;await vm.ConnectCommand.ExecuteAsync(null);await vm.SearchCommand.ExecuteAsync(null);await vm.OpenResultCommand.ExecuteAsync(client.Songs[1]);Assert.Single(client.Opened);
    }
}

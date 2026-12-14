using System.IO;
using System.Windows;
using Sinalo.App.ViewModels;
using Sinalo.App.Views;
using Sinalo.Application.Liturgy;
using Sinalo.Application.LouvorJa;
using Sinalo.Application.Monitors;
using Sinalo.Application.Playback;
using Sinalo.Infrastructure;
using Sinalo.Infrastructure.LouvorJa;

namespace Sinalo.App;

public partial class MainWindow
{
    private LiturgyView? _liturgyView;
    private LiturgyActionDispatcher? _liturgyDispatcher;
    private string? _liturgyOwnerId;
    private Guid? _liturgyVideoSession;
    private bool _liturgyClosingConfirmed;
    internal LouvorJaIntegrationViewModel? LiturgyFlute => _louvorJaView?.Model;
    private void InitializeLiturgy()
    {
        Closing+=async(_,args)=>
        {
            if(_liturgyClosingConfirmed||_liturgyView?.Model is not {} model||(!model.IsEditing&&!model.IsBusy))return;
            args.Cancel=true;
            if(model.IsBusy){UiDialog.Inform(this,"Operação em andamento","Aguarde a gravação/consulta terminar e tente fechar novamente.");return;}
            if(await model.ResolvePendingAsync()){_liturgyClosingConfirmed=true;Close();}
        };
    }
    private async void LiturgyWorkspace_Click(object sender,RoutedEventArgs e)
    {
        if(!await CanLeaveLibraryAsync())return;
        if(_liturgyView is null)
        {
            var data=new LocalSinaloPathService().GetPaths().DataPath;
            var model=new LiturgyViewModel(new LocalLiturgyStore(Path.Combine(data,"liturgia.json"),Path.Combine(data,"liturgia-experimento.json")))
            {
                ReadLibrary=async()=>Library is null?[]:await Library.AllMediaAsync(),
                Execute=ExecuteLiturgyAsync,
                OpenFluteManually=OpenLiturgyFluteManuallyAsync,
                ConfirmPending=()=>UiDialog.ChooseUnsavedChanges(this) switch {UiDialog.UnsavedChoice.Save=>LibraryEditDecision.Save,UiDialog.UnsavedChoice.Discard=>LibraryEditDecision.Discard,_=>LibraryEditDecision.Cancel}
            };
            _liturgyView=new(this,model);LiturgyWorkspaceHost.Content=_liturgyView;
            _liturgyView.BindFluteSearch(LiturgyFlute);
        }
        (DataContext as HomeViewModel)?.SelectLiturgyWorkspace();
        await _liturgyView.Model.LoadAsync();
    }
    private async Task<string> OpenLiturgyFluteManuallyAsync(LiturgyItem item)
    {
        var store = LouvorJaConfigurationStore;
        var token = _louvorJaWindowLifetime.Token;
        var saved = store is null ? null : await store.LoadAsync(token);
        if (store is not null && saved?.Enabled == true)
            (saved, _) = await store.LoadForConnectionAsync(token);
        return await new LouvorJaManualLauncher(new WindowsLouvorJaProcessMonitor())
            .OpenAsync(saved, item.SongName ?? item.Title, token);
    }

    internal async Task<string?> FluteConflictAsync(bool allowManualConfirmation = false)
    {
        if(LiturgyFlute is not {} flute)return null;
        if(flute.ConnectionState==LouvorJaConnectionState.Closed)return null;
        if(flute.IsWorking||flute.IsOpeningSong)return "Aguarde o comando em andamento no Flute.";
        if(flute.CanRefresh)await flute.RefreshCommand.ExecuteAsync(null);
        if(flute.ConnectionState==LouvorJaConnectionState.Closed)return null;
        var conflict = LiturgyFluteOutputGuard.Check(flute.State,allowManualConfirmation ? () => UiDialog.Confirm(this,
            "Conferir a saída do Flute",
            "O Sinalo não conseguiu verificar o Flute. Confira se não há som nem projeção ativa antes de usar a saída do Sinalo. A confirmação vale só para esta ação.",
            "Confirmei · continuar") : null);
        // A consulta em segundo plano pode voltar com mídia ativa enquanto o diálogo está aberto.
        return conflict ?? (flute.State is {Type:not "idle"} active ? LiturgyFluteOutputGuard.Check(active) : null);
    }
    internal async Task<string> PlayLiturgyVideoAsync(string id)=>(await PlayLocalMediaAsync(id)).Message;
    private async Task<PlaybackResult> PlayLocalMediaAsync(string id,bool allowManualConfirmation=false)
    {
        if(Library is null||DataContext is not HomeViewModel {SelectedPlaybackScreen:{} screen} home)return new(false,"Selecione uma tela de saída no Sinalo.");
        if(home.WorshipTimer.CanControlAudio||home.IsPresentationOpen||home.Timer.IsRunning||home.WorshipTimer.IsRunning||home.Raffle.IsAnimating)return new(false,"Encerre as ferramentas, o áudio e a projeção antes de reproduzir.");
        if(Playback?.Snapshot.IsActive==true)return new(false,"Encerre o vídeo ativo antes de abrir outro.");
        if(await FluteConflictAsync(allowManualConfirmation) is {} conflict)return new(false,conflict);
        var options=new PlaybackLaunchOptions(screen.ScreenNumber);
        if(MonitorService is not null)
        {
            var output=OutputSelectionResolver.Resolve(new PlaybackConfiguration(screen.ScreenNumber,screen.MonitorKey),await MonitorService.GetOutputsAsync());
            if(output is null)return new(false,"A tela selecionada não está disponível.");
            options=new(output);
        }
        return await Library.PlayMediaAsync(id,options);
    }
    private async Task<string> ExecuteLiturgyAsync(LiturgyItem item)
    {
        var dispatcher=_liturgyDispatcher??=new LiturgyActionDispatcher(async id=>
            {var playback=await PlayLocalMediaAsync(id,allowManualConfirmation:true);return new(playback.Started,playback.Message);},async (id,title)=>
            {
                if(LiturgyFlute is not {IsConnected:true} flute)return new(false,"O Flute não está conectado. Use Abrir Flute para operação manual.");
                var sequence=flute.ConfirmedOpenSequence;
                await flute.OpenSongAsync(new(id,title,"",false),LouvorJaMode.Sung);
                return new(flute.ConfirmedOpenSequence>sequence,flute.Message);
            },value=> {_liturgyView?.ShowTool(value);return Task.FromResult(new LiturgyActionResult(false,"Controles abertos. Aplicar configuração e iniciar são ações separadas."));});
        var result=await dispatcher.ExecuteAsync(item);
        if(result.Started&&_liturgyView is not null){_liturgyView.Model.CurrentId=item.Id;_liturgyOwnerId=item.Id;_liturgyVideoSession=item.Kind==LiturgyKind.Video?Playback?.Snapshot.SessionId:null;}
        return result.Message;
    }
    internal Task ApplyLiturgyPresetAsync(LiturgyItem? item)
    {
        if(item is null||DataContext is not HomeViewModel home)return Task.CompletedTask;
        item=_liturgyView?.Model.FindOccurrence(item.Id)??throw new InvalidOperationException("O item foi removido. Abra outra ferramenta pelo roteiro.");
        if(home.Timer.IsRunning||home.WorshipTimer.IsRunning||home.WorshipTimer.CanControlAudio||home.Raffle.IsAnimating||home.IsPresentationOpen||Playback?.Snapshot.IsActive==true)throw new InvalidOperationException("Pare as ferramentas/mídias e feche a projeção antes de aplicar uma configuração.");
        var p=item.Preset;
        switch(item.Kind)
        {
            case LiturgyKind.Timer:
                home.Timer.SelectedDirection=home.Timer.Directions.First(x=>(x.Value==Sinalo.Application.Timer.TimerDirection.CountDown)==p.CountDown);
                home.Timer.CountdownDurationText=TimeSpan.FromMinutes(p.Minutes).ToString(@"hh\:mm\:ss");home.Timer.SelectedFormat=home.Timer.DisplayFormats.First(x=>x.Value==p.Format);home.Timer.ApplyConfiguration();break;
            case LiturgyKind.WorshipTimer:
                if(p.UseTargetTime&&TimeOnly.Parse(p.TargetTime)<=TimeOnly.FromDateTime(DateTime.Now))throw new InvalidOperationException("A hora de término já passou. Ajuste o item antes de aplicar.");
                var timer=home.WorshipTimer;timer.SelectedMode=timer.Modes.First(x=>(x.Value==Sinalo.Application.WorshipTimer.WorshipTimerMode.TargetTime)==p.UseTargetTime);timer.TargetTimeText=p.TargetTime;timer.DurationMinutesText=p.Minutes.ToString();timer.StopAtZero=p.StopAtZero;timer.PlayOpening=p.Opening;timer.PlayFiveMinutes=p.FiveMinutes;timer.PlayOneMinute=p.OneMinute;timer.AudioVolume=p.Volume/100d;timer.ApplyConfiguration();break;
            case LiturgyKind.Raffle:home.Raffle.AnimationSecondsText=p.AnimationSeconds.ToString();break;
        }
        _liturgyView!.Model.Message="Configuração aplicada. Nada foi iniciado.";return Task.CompletedTask;
    }
    internal async Task StopLiturgySongAsync()
    {
        if(LiturgyFlute is not {CanRefresh:true} flute)throw new InvalidOperationException("Reconecte ao Flute ou encerre a música diretamente nele.");
        await flute.RefreshCommand.ExecuteAsync(null);if(flute.CloseCommand.CanExecute(null))await flute.CloseCommand.ExecuteAsync(null);
        if(_liturgyView is not null)_liturgyView.Model.Message=flute.Message;
    }
    internal async Task StopLiturgyVideoAsync()
    {
        if(Playback?.StopCommand.CanExecute(null)!=true)throw new InvalidOperationException("Sem vídeo controlável; confira o player externo.");
        await Playback.StopCommand.ExecuteAsync(null);
    }
    internal async Task<bool> CanUseToolAsync(string kind)
    {
        if(DataContext is not HomeViewModel home)return false;
        string? reason=Playback?.Snapshot.IsActive==true?"Encerre o vídeo ativo antes de iniciar a ferramenta.":
            home.IsPresentationOpen&&_presentationSceneKind!=kind?"Feche a projeção da outra ferramenta antes de continuar.":
            kind!="timer"&&home.Timer.IsRunning?"Pause o Cronômetro antes de iniciar outro recurso.":
            kind!="worship"&&(home.WorshipTimer.IsRunning||home.WorshipTimer.CanControlAudio)?"Desligue o Cronômetro de Culto e pare seu áudio antes de iniciar outro recurso.":
            kind!="raffle"&&home.Raffle.IsAnimating?"Aguarde o sorteio terminar.":await FluteConflictAsync(home.IsLiturgyWorkspace);
        if(reason is not null){home.OperationMessage=reason;if(_liturgyView is not null)_liturgyView.Model.Message=reason;return false;}
        return true;
    }
    internal void MarkLiturgyToolStarted(string kind,object sender)
    {
        _liturgyOwnerId=null;_liturgyVideoSession=null;
        if(_liturgyView?.OpenTool is not {} tool||sender is not DependencyObject node)return;
        while(node is not null)
        {
            if(ReferenceEquals(node,_liturgyView)){_liturgyView.Model.CurrentId=tool.Id;_liturgyOwnerId=tool.Id;return;}
            node=System.Windows.Media.VisualTreeHelper.GetParent(node);
        }
    }
    private void RefreshLiturgyOperation(HomeViewModel home)
    {
        if(_liturgyVideoSession is {} session&&Playback?.Snapshot.SessionId!=session){_liturgyOwnerId=null;_liturgyVideoSession=null;}
        var owner=_liturgyOwnerId is null?null:_liturgyView?.Model.FindOccurrence(_liturgyOwnerId)?.Title??"Ocorrência removida; o recurso continua controlável";
        _liturgyView?.UpdateOperation(home,LiturgyFlute,owner);
    }
}

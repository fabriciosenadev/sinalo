using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Sinalo.Application.Liturgy;
using Sinalo.App.ViewModels;

namespace Sinalo.App.Views;

public partial class LiturgyView : System.Windows.Controls.UserControl
{
    public LiturgyViewModel Model { get; }
    private readonly MainWindow _main;
    private bool _selecting;
    private LouvorJaIntegrationViewModel? _searchFlute;
    internal LiturgyItem? OpenTool { get; private set; }
    public LiturgyView(MainWindow main,LiturgyViewModel model)
    {
        _main=main;Model=model;InitializeComponent();DataContext=model;
        _selecting=true;DaySelector.SelectedItem=model.Day;_selecting=false;
        model.PropertyChanged+=ModelChanged;
        Loaded+=async(_,_)=>await model.LoadAsync();
        SongSearch.IsVisibleChanged += (_, _) => RefreshSongSearchAvailability();
        main.DataContextChanged+=(_,_)=> { if(ToolHost.Content is FrameworkElement tool)tool.DataContext=main.DataContext; };
    }
    internal void BindFluteSearch(LouvorJaIntegrationViewModel? flute)
    {
        if (_searchFlute is not null) _searchFlute.PropertyChanged -= FluteSearchStateChanged;
        Model.UpdateSongSearchAvailability(false, SongSearch.IsVisible);
        _searchFlute = flute;
        Model.SearchSongs = flute is null ? null : flute.SearchCatalogAsync;
        if (flute is not null) flute.PropertyChanged += FluteSearchStateChanged;
        RefreshSongSearchAvailability();
    }
    private void FluteSearchStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(LouvorJaIntegrationViewModel.IsConnected)) RefreshSongSearchAvailability();
    }
    private void RefreshSongSearchAvailability() => Model.UpdateSongSearchAvailability(_searchFlute?.IsConnected == true, SongSearch.IsVisible);
    private void ModelChanged(object? sender,PropertyChangedEventArgs e)
    {
        if(e.PropertyName==nameof(Model.Selected)){_selecting=true;ItemList.SelectedItem=Model.Selected;_selecting=false;}
    }
    private async void Day_Changed(object sender,SelectionChangedEventArgs e)
    {
        if(_selecting||DaySelector.SelectedItem is not string day||day==Model.Day)return;
        if(await Model.ResolvePendingAsync()){Model.SelectDay(day);return;}
        _selecting=true;DaySelector.SelectedItem=Model.Day;_selecting=false;
    }
    private async void Item_Changed(object sender,SelectionChangedEventArgs e)
    {
        if(_selecting||Model.IsBusy||ReferenceEquals(ItemList.SelectedItem,Model.Selected))return;
        var next=ItemList.SelectedItem as LiturgyItem;
        if(await Model.ResolvePendingAsync()){Model.SelectItem(next);return;}
        _selecting=true;ItemList.SelectedItem=Model.Selected;_selecting=false;
    }
    internal void ShowTool(LiturgyItem item)
    {
        OpenTool=item;
        ToolHost.Content=item.Kind switch {LiturgyKind.Timer=>new TimerView(),LiturgyKind.WorshipTimer=>new WorshipTimerView(),LiturgyKind.Raffle=>new RaffleView(),_=>null};
        if(ToolHost.Content is FrameworkElement view)view.DataContext=_main.DataContext;
        OperationState.Text=$"Controles compartilhados: {item.Title}. Abrir não inicia. Aplicar preset requer ferramenta parada. Fechar projeção não para a contagem.";
        OperationTab.IsSelected=true;
    }
    internal void UpdateOperation(HomeViewModel home,LouvorJaIntegrationViewModel? flute,string? owner)
    {
        FluteControls.DataContext=flute;FluteControls.Visibility=flute is null?Visibility.Collapsed:Visibility.Visible;
        LiveState.Text=$"{(owner is null?"Sessões compartilhadas · sem ocorrência de origem confirmada":$"Última ação confirmada pelo roteiro: {owner}")}\nCronômetro: {home.Timer.StateLabel} · Culto: {home.WorshipTimer.StateLabel} · Áudio: {home.WorshipTimer.AudioStateLabel} · Sorteio: {home.Raffle.StatusLabel}";
    }
    private bool Confirm(string title,string message)=>UiDialog.Confirm(_main,title,message,"Confirmar");
    private async void Action_Click(object sender,RoutedEventArgs e)
    {
        if(sender is not System.Windows.Controls.Button {Tag:string action})return;
        switch(action)
        {
            case "save": await Model.SaveEditAsync();break;
            case "cancel": Model.CancelEdit();break;
            case "videos": await Model.LoadVideosAsync();break;
            case "preset": await Model.RunAsync(()=>_main.ApplyLiturgyPresetAsync(OpenTool));break;
            case "stopSong": await Model.RunAsync(_main.StopLiturgySongAsync);break;
            case "stopVideo": await Model.RunAsync(_main.StopLiturgyVideoAsync);break;
            default:
                if(!await Model.ResolvePendingAsync())return;
                switch(action)
                {
                    case "new":await Model.NewAsync(()=>Confirm("Substituir roteiro?","Substitui somente o roteiro e vínculos locais. Não apaga mídias nem altera o .ja original."));break;
                    case "import":var dialog=new Microsoft.Win32.OpenFileDialog {Filter="Liturgia Louvor JA (*.ja)|*.ja"};if(dialog.ShowDialog(_main)==true)await Model.ImportAsync(dialog.FileName,()=>Confirm("Substituir roteiro?","O roteiro local e seus vínculos serão substituídos. O original e as mídias serão preservados."));break;
                    case "add":Model.BeginEdit(true);break;
                    case "edit":Model.BeginEdit(false);break;
                    case "up":await Model.MoveAsync(-1);break;
                    case "down":await Model.MoveAsync(1);break;
                    case "remove":await Model.RemoveAsync(()=>Confirm("Remover item?",$"Remover apenas “{Model.Selected?.Title}” do roteiro? Arquivo, cadastro e eventual reprodução ativa continuam intactos."));break;
                    case "current":Model.MarkCurrent();break;
                    case "previous":Model.Advance(-1);break;
                    case "next":Model.Advance(1);break;
                    case "execute":await Model.ExecuteAsync();break;
                    case "manualFlute":await Model.OpenFluteManuallyAsync();break;
                }
                break;
        }
    }
}

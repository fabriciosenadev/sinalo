using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Sinalo.App.ViewModels;
using Sinalo.Application.Configuration;
using Sinalo.Domain;
using Button = System.Windows.Controls.Button;

namespace Sinalo.App;

public partial class MainWindow
{
    public INavigationPreferenceStore? NavigationPreferenceStore {get;init;}
    public static readonly DependencyProperty ActiveNavigationKeyProperty = DependencyProperty.Register(
        nameof(ActiveNavigationKey),typeof(string),typeof(MainWindow),new PropertyMetadata(""));
    public string ActiveNavigationKey => (string)GetValue(ActiveNavigationKeyProperty);
    private HomeViewModel? _navigationHome;
    private LibraryViewModel? _navigationLibrary;
    private bool _navigationLoaded,_applyingNavigation,_navigationClosed,_closingNavigation;
    private string? _lastNavigationKey;
    private Task _navigationWrite=Task.CompletedTask;
    private readonly CancellationTokenSource _navigationLifetime=new();
    internal Task PendingNavigationSave => _navigationWrite;

    private void InitializeNavigation()
    {
        DataContextChanged+=(_,_)=>BindNavigation();
        Loaded+=async(_,_)=>{BindNavigation();await LoadNavigationPreferencesAsync();};
        CustomCategories.CollectionChanged+=(_,_)=>UpdateNavigationSelection();
        IntegrationNavigation.IsVisibleChanged+=(_,_)=>UpdateNavigationSelection();
        NavigationScrollViewer.Loaded+=(_,_)=>UpdateNavigationSelection();
        Closing+=async(_,e)=>
        {
            if(_closingNavigation || _navigationWrite.IsCompleted)return;
            e.Cancel=true;
            _closingNavigation=true;
            try { await _navigationWrite.WaitAsync(TimeSpan.FromSeconds(2)); }
            catch(Exception) { _navigationLifetime.Cancel(); }
            if(!Dispatcher.HasShutdownStarted)Close();
        };
        Closed+=(_,_) =>
        {
            _navigationClosed=true;_navigationLifetime.Cancel();
            if(_navigationHome is not null)_navigationHome.PropertyChanged-=NavigationChanged;
            if(_navigationLibrary is not null)_navigationLibrary.PropertyChanged-=NavigationChanged;
        };
    }
    private void BindNavigation()
    {
        if(_navigationHome is not null)_navigationHome.PropertyChanged-=NavigationChanged;
        if(_navigationLibrary is not null)_navigationLibrary.PropertyChanged-=NavigationChanged;
        _navigationHome=DataContext as HomeViewModel;_navigationLibrary=Library;
        if(_navigationHome is not null)_navigationHome.PropertyChanged+=NavigationChanged;
        if(_navigationLibrary is not null)_navigationLibrary.PropertyChanged+=NavigationChanged;
        UpdateNavigationSelection();
    }
    private void NavigationChanged(object? sender,PropertyChangedEventArgs e)
    {
        if(e.PropertyName is nameof(HomeViewModel.IsGeneralLibraryWorkspace) or nameof(HomeViewModel.IsLibraryWorkspace)
            or nameof(HomeViewModel.IsLinkedVideoWorkspace) or nameof(HomeViewModel.IsLouvorJaWorkspace)
            or nameof(HomeViewModel.IsTimerWorkspace) or nameof(HomeViewModel.IsWorshipTimerWorkspace)
            or nameof(HomeViewModel.IsRaffleWorkspace) or nameof(HomeViewModel.SelectedSource)
            or nameof(LibraryViewModel.CategoryFilter)) UpdateNavigationSelection();
    }
    internal async Task LoadNavigationPreferencesAsync()
    {
        _navigationLoaded=false;
        try
        {
            var preference=NavigationPreferenceStore is null ? new NavigationPreferences() : await NavigationPreferenceStore.LoadAsync(_navigationLifetime.Token);
            if(_navigationClosed)return;
            _applyingNavigation=true;
            ProgramsNavigationGroup.IsExpanded=preference.Programs;
            CategoriesNavigationGroup.IsExpanded=preference.Categories;
            ToolsNavigationGroup.IsExpanded=preference.Tools;
            IntegrationsNavigationGroup.IsExpanded=preference.Integrations;
            _applyingNavigation=false;
            _navigationLoaded=true;
            _lastNavigationKey=null;UpdateNavigationSelection();
        }
        catch(OperationCanceledException) {}
        catch(Exception)
        {
            if(!_navigationClosed && DataContext is HomeViewModel home)
                home.OperationMessage="Não foi possível ler a preferência de navegação. Os padrões serão usados; o arquivo não será sobrescrito.";
        }
        finally { _applyingNavigation=false; }
    }
    internal void UpdateNavigationSelection()
    {
        if(_navigationClosed || ProgramsNavigationGroup is null)return;
        var h=DataContext as HomeViewModel;
        var category=h?.IsGeneralLibraryWorkspace==true ? Library?.CategoryFilter : null;
        var key=h switch
        {
            {IsLinkedVideoWorkspace:true}=>"link",
            {IsLouvorJaWorkspace:true}=>"integration:flute",
            {IsTimerWorkspace:true}=>"tool:timer",
            {IsWorshipTimerWorkspace:true}=>"tool:worship",
            {IsRaffleWorkspace:true}=>"tool:raffle",
            {IsGeneralLibraryWorkspace:true} when category is {Id:not "*",IsSystem:false}=>"category:"+category.Id,
            {IsGeneralLibraryWorkspace:true}=>"library",
            {IsLibraryWorkspace:true}=>"program:"+h.SelectedSource,
            _=>""
        };
        SetValue(ActiveNavigationKeyProperty,key);
        ProgramsNavigationGroup.Header="Programas de vídeo"+(key.StartsWith("program:")?" • ativo":"");
        CategoriesNavigationGroup.Header="Minhas categorias"+(key.StartsWith("category:")?" • ativa":"");
        ToolsNavigationGroup.Header="Ferramentas"+(key.StartsWith("tool:")?" • ativa":"");
        IntegrationsNavigationGroup.Header="Integrações"+(key.StartsWith("integration:")?" • ativa":"");
        EmptyCategoriesHint.Visibility=CustomCategories.Count==0?Visibility.Visible:Visibility.Collapsed;
        if(!_navigationLoaded || key==_lastNavigationKey)return;
        _lastNavigationKey=key;
        var group=key.StartsWith("program:")?ProgramsNavigationGroup:key.StartsWith("category:")?CategoriesNavigationGroup:
            key.StartsWith("tool:")?ToolsNavigationGroup:key.StartsWith("integration:")?IntegrationsNavigationGroup:null;
        if(group is not null)
        {
            group.IsExpanded=true;
            Dispatcher.BeginInvoke(()=>
            {
                if(_navigationClosed || ActiveNavigationKey!=key)return;
                var selected=NavigationButtons(group).FirstOrDefault(NavigationSelection.GetIsSelected);
                (selected as FrameworkElement ?? group).BringIntoView();
            });
        }
    }
    private static IEnumerable<Button> NavigationButtons(DependencyObject root)
    {
        for(var i=0;i<System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);i++)
        {
            var child=System.Windows.Media.VisualTreeHelper.GetChild(root,i);
            if(child is Button button)yield return button;
            foreach(var nested in NavigationButtons(child))yield return nested;
        }
    }
    private void NavigationExpansionChanged(object sender,RoutedEventArgs e)
    {
        if(!_navigationLoaded || _applyingNavigation || _navigationClosed || NavigationPreferenceStore is null)return;
        var preference=new NavigationPreferences(ProgramsNavigationGroup.IsExpanded,CategoriesNavigationGroup.IsExpanded,
            ToolsNavigationGroup.IsExpanded,IntegrationsNavigationGroup.IsExpanded);
        _navigationWrite=SaveNavigationPreferencesAsync(_navigationWrite,preference);
    }
    private async Task SaveNavigationPreferencesAsync(Task previous,NavigationPreferences preference)
    {
        try
        {
            await previous;
            await NavigationPreferenceStore!.SaveAsync(preference,_navigationLifetime.Token);
        }
        catch(OperationCanceledException) {}
        catch(Exception)
        {
            if(!_navigationClosed && DataContext is HomeViewModel home)
                home.OperationMessage="Não foi possível salvar os grupos abertos. A navegação continua disponível; confira o acesso à pasta de dados.";
        }
    }
    internal async Task OpenAddVideoAsync(string? requestedCategoryId=null)
    {
        if(DataContext is not HomeViewModel home || !await CanLeaveLibraryAsync())return;
        if(requestedCategoryId is null)
        {
            if(home.IsLibraryWorkspace)
            {
                var source=home.Sources.FirstOrDefault(x=>x.Name==home.SelectedSource)?.Source;
                if(source is not null)requestedCategoryId=MediaCategory.ForSource(source.Value);
            }
            else if(home.IsGeneralLibraryWorkspace && Library?.CategoryFilter is {Id:not "*"} filter)
                requestedCategoryId=filter.Id;
        }
        var old=home.SelectedLinkedVideoDestination;
        var desired=requestedCategoryId is null ? null : home.LinkedVideoDestinations.FirstOrDefault(x=>x.CategoryId==requestedCategoryId ||
            (x.CategoryId is null && requestedCategoryId==MediaCategory.ForSource(x.Source)));
        if(desired is not null && old is not null &&
            (desired.CategoryId??MediaCategory.ForSource(desired.Source))!=(old.CategoryId??MediaCategory.ForSource(old.Source)) &&
            !string.IsNullOrWhiteSpace(home.LinkedVideoUrl) &&
            !UiDialog.Confirm(this,"Alterar a categoria do vídeo em edição?",
                "O link, a consulta e a qualidade serão preservados. Apenas a categoria do próximo download será alterada. Downloads já enfileirados não mudam."))return;
        if(!ReferenceEquals(DataContext,home))return;
        if(Categories is not null)
        {
            await RefreshCategoriesAsync();
            if(!ReferenceEquals(DataContext,home))return;
            desired=home.LinkedVideoDestinations.FirstOrDefault(x=>x.CategoryId==requestedCategoryId);
            old=old is null ? null : home.LinkedVideoDestinations.FirstOrDefault(x=>x.CategoryId==old.CategoryId && x.Source==old.Source);
            if(desired is not null)
            {
                try { await Categories.ValidateDestinationAsync(desired.CategoryId!); }
                catch(Exception) { desired=null; }
            }
        }
        home.SelectLinkedVideoWorkspace();
        home.SelectedLinkedVideoDestination=requestedCategoryId is null ? old : desired;
        if(requestedCategoryId is not null && desired is null)
            home.LinkedVideoStatus="A categoria não está mais disponível. Escolha um destino válido antes de baixar.";
    }
}

using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Sinalo.App;
using Sinalo.App.Views;
using Sinalo.App.ViewModels;
using Sinalo.Application.Liturgy;
using Sinalo.Application.Synchronization;
using Sinalo.Domain;
using Sinalo.Infrastructure;

namespace Sinalo.Tests.EndToEnd;

[Collection(WpfInterfaceCollection.Name)]
public sealed class LiturgyWorkspaceTests
{
    private static void Ui(Func<Task> action)
    {
        Exception? error=null;
        var thread=new Thread(()=>
        {
            var dispatcher=Dispatcher.CurrentDispatcher;
            dispatcher.BeginInvoke(async()=> {try{await action();}catch(Exception e){error=e;}finally{dispatcher.BeginInvokeShutdown(DispatcherPriority.Background);}});
            Dispatcher.Run();
        });
        thread.SetApartmentState(ApartmentState.STA);thread.Start();Assert.True(thread.Join(TimeSpan.FromSeconds(30)));Assert.Null(error);
    }
    [Theory]
    [InlineData(640,600)][InlineData(1100,800)]
    public void ViewLoadsInBothBuilds_AndEditorActionsPersist(int width,int height)
    {
        Ui(async()=>
        {
            var root=Directory.CreateTempSubdirectory("sinalo-liturgy-ui-");
            var main=new MainWindow();
            var model=new LiturgyViewModel(new LocalLiturgyStore(Path.Combine(root.FullName,"liturgia.json")));
            var view=new LiturgyView(main,model);
            var host=new Window {Width=width,Height=height,Content=view};
            host.Resources.MergedDictionaries.Add(new ResourceDictionary {Source=new Uri("/Sinalo.App;component/VisualIdentity.xaml",UriKind.Relative)});
            SystemThemeService.ApplyToResources(host.Resources,width>700);
            host.SetResourceReference(Window.BackgroundProperty,"Brush.Window");host.SetResourceReference(Window.ForegroundProperty,"Brush.TextPrimary");
            try
            {
                await model.LoadAsync();host.Show();
                var add=Descendants(view).OfType<System.Windows.Controls.Button>().Single(b=>Equals(b.Tag,"add"));add.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
                Assert.True(model.IsEditing);model.SelectedKind=model.Kinds.Single(k=>k.Kind==LiturgyKind.Note);model.Title="Abertura";model.Observation="Preparar o culto";
                await model.SaveEditAsync();Assert.Single(model.Items);
                view.Measure(new Size(width,height));view.Arrange(new Rect(0,0,width,height));view.UpdateLayout();Assert.True(view.ActualHeight>0);
                var selected=(ListBox)view.FindName("ItemList");selected.SelectedItem=model.Items[0];
                Assert.Null(model.CurrentId);
                Descendants(view).OfType<System.Windows.Controls.Button>().Single(b=>Equals(b.Tag,"current")).RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
                Assert.Equal(model.Items[0].Id,model.CurrentId);
                Assert.False(model.IsBusy);Assert.True(File.Exists(Path.Combine(root.FullName,"liturgia.json")));
                if(Environment.GetEnvironmentVariable("SINALO_UI_ARTIFACTS") is {} artifacts)
                {
                    Directory.CreateDirectory(artifacts);model.BeginEdit(true);model.SelectedKind=model.Kinds.Single(x=>x.Kind==LiturgyKind.Timer);model.Title="Tempo da mensagem";
                    view.Measure(new Size(width,height));view.Arrange(new Rect(0,0,width,height));view.UpdateLayout();
                    var bitmap=new System.Windows.Media.Imaging.RenderTargetBitmap(width,height,96,96,System.Windows.Media.PixelFormats.Pbgra32);bitmap.Render(view);
                    var encoder=new System.Windows.Media.Imaging.PngBitmapEncoder();encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));using var output=File.Create(Path.Combine(artifacts,$"liturgia-{width}.png"));encoder.Save(output);
                }
            }
            finally {model.CancelEdit();host.Close();main.Close();root.Delete(true);}
        });
    }
    private static IEnumerable<DependencyObject> Descendants(DependencyObject root)
    {
        for(int i=0;i<System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);i++)
        {var child=System.Windows.Media.VisualTreeHelper.GetChild(root,i);yield return child;foreach(var nested in Descendants(child))yield return nested;}
    }
    [Fact]
    public void ManualSongShowsAnExplicitActionWithoutUsingTheRemoteAction()
    {
        Ui(async()=>
        {
            var root=Directory.CreateTempSubdirectory("sinalo-liturgy-manual-");
            var main=new MainWindow();
            var store=new LocalLiturgyStore(Path.Combine(root.FullName,"liturgia.json"));
            await store.SaveAsync(new([new("Sábado",[new("Hino manual","",LiturgyKind.Song)])]));
            var opened=new List<string>();
            var model=new LiturgyViewModel(store)
            {
                Execute=_=>throw new InvalidOperationException("O modo manual não usa a ação remota."),
                OpenFluteManually=item=>{opened.Add(item.Title);return Task.FromResult("Procure o hino no Flute.");}
            };
            var view=new LiturgyView(main,model);
            var host=new Window{Width=740,Height=650,Content=view};
            try
            {
                await model.LoadAsync();
                host.Show();
                var list=(ListBox)view.FindName("ItemList");
                list.SelectedItem=Assert.Single(model.Items);
                host.UpdateLayout();
                var manual=Descendants(view).OfType<System.Windows.Controls.Button>().Single(b=>Equals(b.Tag,"manualFlute"));
                var remote=Descendants(view).OfType<System.Windows.Controls.Button>().Single(b=>Equals(b.Tag,"execute"));
                Assert.True(manual.IsVisible);
                Assert.False(remote.IsEnabled);
                manual.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
                Assert.Equal("Hino manual",Assert.Single(opened));
                Assert.Null(model.CurrentId);
                Assert.Contains("Procure",model.Message);
            }
            finally {host.Close();main.Close();root.Delete(true);}
        });
    }
    [Fact]
    public void LiturgyUsesSharedDynamicSearchAndResultButtonLinksWithoutPlaying()
    {
        Ui(async() =>
        {
            var root = Directory.CreateTempSubdirectory("sinalo-liturgy-search-");
            var main = new MainWindow();
            var model = new LiturgyViewModel(new LocalLiturgyStore(Path.Combine(root.FullName,"liturgia.json")))
                { SearchDelay = TimeSpan.FromMilliseconds(25) };
            Sinalo.Application.LouvorJa.LouvorJaSong song = new(10,"Hino de teste","Autor",false);
            model.SearchSongs = (query,_) => Task.FromResult<IReadOnlyList<Sinalo.Application.LouvorJa.LouvorJaSong>>(query=="Hino"?[song]:[]);
            var view = new LiturgyView(main, model);
            var host = new Window { Width=640,Height=650,Content=view };
            host.Resources.MergedDictionaries.Add(new ResourceDictionary { Source=new Uri("/Sinalo.App;component/VisualIdentity.xaml",UriKind.Relative) });
            SystemThemeService.ApplyToResources(host.Resources,true);
            try
            {
                host.Show(); await model.LoadAsync(); model.BeginEdit(true);
                model.SelectedKind = model.Kinds.Single(k=>k.Kind==LiturgyKind.Song);
                model.UpdateSongSearchAvailability(true,true);
                var search=(FluteSongSearchView)view.FindName("SongSearch");
                var input=(System.Windows.Controls.TextBox)search.FindName("SearchInput");
                input.Text="Hino";
                using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(5));
                while(model.IsSearching || model.Songs.Count==0) await Task.Delay(10,timeout.Token);
                host.UpdateLayout();
                var button=Descendants(search).OfType<System.Windows.Controls.Button>().Single(b=>ReferenceEquals(b.CommandParameter,song));
                Assert.Equal("Vincular ao roteiro",button.Content);
                Assert.Same(model.OpenResultCommand,button.Command);
                Assert.True(button.IsEnabled);
                button.Command.Execute(button.CommandParameter);
                Assert.Empty(model.Items); Assert.Null(model.CurrentId);
                await model.SaveEditAsync();
                Assert.Equal(song.Id,Assert.Single(model.Items).SongId);
            }
            finally { model.CancelEdit();host.Close();main.Close();root.Delete(true); }
        });
    }
    [Theory]
    [InlineData(false,640)]
    [InlineData(true,1100)]
    public void FluteResultButtonBindsToItsSongAndTracksChosenMode(bool dark,int width)
    {
        Ui(async()=>
        {
            using var view=new LouvorJaIntegrationView(useSimulator:true);
            var host=new Window {Width=width,Height=800,Content=view};
            host.Resources.MergedDictionaries.Add(new ResourceDictionary {Source=new Uri("/Sinalo.App;component/VisualIdentity.xaml",UriKind.Relative)});
            SystemThemeService.ApplyToResources(host.Resources,dark);
            try
            {
                host.Show();await view.Model.ConnectCommand.ExecuteAsync(null);
                view.Model.Query="Canção";await view.Model.SearchCommand.ExecuteAsync(null);host.UpdateLayout();
                Assert.True(view.Model.Songs.Count>=2);
                var first=view.Model.Songs[0];var second=view.Model.Songs[1];view.Model.SelectedSong=first;
                var button=Descendants(view).OfType<System.Windows.Controls.Button>().Single(b=>ReferenceEquals(b.CommandParameter,second));
                Assert.Same(view.Model.OpenResultCommand,button.Command);Assert.True(button.IsEnabled);
                Assert.Equal("Reproduzir no Flute",button.Content);
                view.Model.SelectedMode=view.Model.Modes.Single(m=>m.Mode==Sinalo.Application.LouvorJa.LouvorJaMode.Instrumental);
                host.UpdateLayout();Assert.False(button.IsEnabled);
                view.Model.SelectedMode=view.Model.Modes.Single(m=>m.Mode==Sinalo.Application.LouvorJa.LouvorJaMode.Silent);
                host.UpdateLayout();Assert.True(button.IsEnabled);Assert.Equal("Exibir letra no Flute",button.Content);
                Assert.Equal("idle",view.Model.State!.Type);
                await view.Model.OpenResultCommand.ExecuteAsync(button.CommandParameter);
                Assert.Equal(second.Name,view.Model.State!.Title);Assert.Equal(second.Id,view.Model.SelectedSong!.Id);
            }
            finally {host.Close();}
        });
    }
    [Fact]
    public void OpeningSharedTimerControlsDoesNotResetRunningSession()
    {
        Ui(async()=>
        {
            var root=Directory.CreateTempSubdirectory("sinalo-tools-ui-");
            var home=new HomeViewModel(new SaturdayWindowService(),new LocalSinaloPathService(),[]);
            var main=new MainWindow {DataContext=home};
            var model=new LiturgyViewModel(new LocalLiturgyStore(Path.Combine(root.FullName,"liturgia.json")));
            var view=new LiturgyView(main,model);main.Content=view;
            try
            {
                main.Show();await model.LoadAsync();home.Timer.StartOrPause();Assert.True(home.Timer.IsRunning);
                typeof(LiturgyView).GetMethod("ShowTool",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(view,[new LiturgyItem("Tempo","",LiturgyKind.Timer)]);
                await Task.Delay(30);Assert.True(home.Timer.IsRunning);
                home.Timer.Reset();
            }
            finally {main.Close();root.Delete(true);}
        });
    }
    [Fact]
    public void WorkspaceSelectionAndReloadPreserveLiturgyWithoutStartingMedia()
    {
        var home=new HomeViewModel(new SaturdayWindowService(),new LocalSinaloPathService(),[]);
        home.SelectLiturgyWorkspace();Assert.True(home.IsLiturgyWorkspace);Assert.False(home.IsLibraryWorkspace);
        home.SetLinkedResult("video-id","Concluído");
        var other=new HomeViewModel(new SaturdayWindowService(),new LocalSinaloPathService(),[]);other.RestoreWorkspaceState(home);
        Assert.True(other.IsLiturgyWorkspace);Assert.Equal("video-id",other.LinkedVideoResultId);
        other.SelectProgram("Minuto de Saúde");Assert.False(other.IsLiturgyWorkspace);Assert.True(other.IsLibraryWorkspace);
        other.SelectLiturgyWorkspace();other.SelectTimerWorkspace();Assert.False(other.IsLiturgyWorkspace);
        other.SelectLiturgyWorkspace();other.SelectLinkedVideoWorkspace();Assert.False(other.IsLiturgyWorkspace);
    }
    [Fact]
    public void QueueResultOnlyEnablesActionsAfterCompletedPublication()
    {
        var home=new HomeViewModel(new SaturdayWindowService(),new LocalSinaloPathService(),[]);
        home.UpdateSynchronizationQueue(new(true,[new(ContentSource.Health,"Pedido",SynchronizationQueueState.Running,"Validando",100,MediaId:"v",IsManualLink:true)]));
        Assert.Null(home.SynchronizationQueueItems[0].MediaId);Assert.False(home.HasLinkedResult);
        home.UpdateSynchronizationQueue(new(false,[new(ContentSource.Health,"Pedido",SynchronizationQueueState.Completed,"Pronto",100,MediaId:"v",IsManualLink:true)]));
        Assert.Equal("v",home.LinkedVideoResultId);Assert.True(home.SynchronizationQueueItems[0].HasMedia);
        home.LinkedVideoUrl="https://youtu.be/another";Assert.Equal("v",home.LinkedVideoResultId);
        home.UpdateSynchronizationQueue(new(false,[new(ContentSource.Health,"Outro",SynchronizationQueueState.Failed,"Erro",null)]));
        Assert.False(home.SynchronizationQueueItems[0].HasMedia);
    }
}

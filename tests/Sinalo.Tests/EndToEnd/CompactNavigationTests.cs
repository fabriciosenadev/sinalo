using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Sinalo.App;
using Sinalo.App.ViewModels;
using Sinalo.Application.Configuration;
using Sinalo.Domain;
using Sinalo.Infrastructure;
using Button=System.Windows.Controls.Button;
namespace Sinalo.Tests.EndToEnd;

[Collection(WpfInterfaceCollection.Name)]
public sealed class CompactNavigationTests
{
    private sealed class Store : INavigationPreferenceStore
    {
        public NavigationPreferences Value=new();
        public bool FailRead,FailWrite;
        public int Writes;
        public Task<NavigationPreferences> LoadAsync(CancellationToken token=default) =>
            FailRead ? Task.FromException<NavigationPreferences>(new System.IO.IOException()) : Task.FromResult(Value);
        public Task SaveAsync(NavigationPreferences value,CancellationToken token=default)
        {if(FailWrite)throw new System.IO.IOException();Writes++;Value=value;return Task.CompletedTask;}
    }
    private static Task Ui(Func<Task> action)
    {
        var done=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread=new Thread(()=>
        {
            var dispatcher=Dispatcher.CurrentDispatcher;
            _=dispatcher.BeginInvoke(async()=>
            {
                try {await action();done.SetResult();}
                catch(Exception e){done.SetException(e);}
                finally {dispatcher.BeginInvokeShutdown(DispatcherPriority.Background);}
            });
            Dispatcher.Run();
        });
        thread.SetApartmentState(ApartmentState.STA);thread.Start();return done.Task;
    }
    private static HomeViewModel Home()=>new(new SaturdayWindowService(),new LocalSinaloPathService(),OfficialContentPrograms.All);
    private static Expander Group(MainWindow window,string name)=>(Expander)window.FindName(name+"NavigationGroup");
    private static async Task Pump()=>await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
    [Fact]
    public Task GroupsPersistWithoutNavigatingAndActiveGroupCanStayCollapsed()=>Ui(async()=>
    {
        var store=new Store();var home=Home();home.SelectGeneralLibraryWorkspace();
        var window=new MainWindow{DataContext=home,NavigationPreferenceStore=store};
        try
        {
            window.Show();await Pump();
            Assert.True(Group(window,"Programs").IsExpanded);
            Assert.False(Group(window,"Tools").IsExpanded);
            Group(window,"Tools").IsExpanded=true;
            await window.PendingNavigationSave;
            Assert.True(home.IsGeneralLibraryWorkspace);Assert.True(store.Value.Tools);
            home.SelectTimerWorkspace();await Pump();
            Assert.True(Group(window,"Tools").IsExpanded);Assert.Equal("tool:timer",window.ActiveNavigationKey);
            Group(window,"Tools").IsExpanded=false;await window.PendingNavigationSave;
            window.UpdateNavigationSelection();Assert.False(Group(window,"Tools").IsExpanded);
            Assert.Contains("ativa",(string)Group(window,"Tools").Header);
            Assert.True(NavigationSelection.GetIsSelected((Button)window.FindName("TimerNavigationButton")));
            Assert.False(NavigationSelection.GetIsSelected((Button)window.FindName("GeneralLibraryNavigationButton")));
            home.SelectGeneralLibraryWorkspace();await Pump();
            Assert.Equal("library",window.ActiveNavigationKey);
            Assert.False(Group(window,"Tools").IsExpanded);
            var second=new MainWindow{DataContext=Home(),NavigationPreferenceStore=store};
            try {second.Show();await Pump();Assert.False(Group(second,"Tools").IsExpanded);}
            finally {second.Close();}
        }
        finally {window.Close();}
    });
    [Theory]
    [InlineData(false,940,580,1.0)]
    [InlineData(true,1280,720,1.25)]
    [InlineData(true,1280,720,1.5)]
    public Task FixedLinksRemainVisibleWhenGroupsScroll(bool dark,int width,int height,double scale)=>Ui(async()=>
    {
        var home=Home();
        var window=new MainWindow{DataContext=home,Width=width,Height=height};
        SystemThemeService.ApplyToResources(window.Resources,dark);
        ((FrameworkElement)window.Content).LayoutTransform=new ScaleTransform(scale,scale);
        try
        {
            window.Show();await Pump();window.Width=width;window.Height=height;
            for(var i=0;i<45;i++)window.CustomCategories.Add(new("category-"+i,"Categoria de teste "+i));
            foreach(var name in new[]{"Programs","Categories","Tools"})Group(window,name).IsExpanded=true;
            window.UpdateLayout();
            var scroll=(ScrollViewer)window.FindName("NavigationScrollViewer");
            Assert.True(scroll.ScrollableHeight>0);
            var library=(Button)window.FindName("GeneralLibraryNavigationButton");
            var before=library.TranslatePoint(new Point(),window).Y;
            scroll.ScrollToBottom();window.UpdateLayout();
            Assert.Equal(before,library.TranslatePoint(new Point(),window).Y);
            Assert.True(library.IsVisible);
            Assert.True(((Button)window.FindName("ScheduleNavigationButton")).IsVisible);
            Assert.True(((Button)window.FindName("LinkedVideoNavigationButton")).IsVisible);
            Assert.True(scroll.ViewportHeight>50);
            Assert.Equal(Visibility.Collapsed,((StackPanel)window.FindName("IntegrationNavigation")).Visibility);
            scroll.ScrollToTop();window.UpdateLayout();
            var bitmap=new System.Windows.Media.Imaging.RenderTargetBitmap((int)window.ActualWidth,(int)window.ActualHeight,96,96,PixelFormats.Pbgra32);
            bitmap.Render(window);
            var encoder=new System.Windows.Media.Imaging.PngBitmapEncoder();
            encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));
            var folder=System.IO.Path.GetFullPath(System.IO.Path.Combine(AppContext.BaseDirectory,"../../../../../TestResults"));
            System.IO.Directory.CreateDirectory(folder);
            using var output=System.IO.File.Create(System.IO.Path.Combine(folder,$"navigation-{dark}-{scale}.png"));
            encoder.Save(output);
        }
        finally {window.Close();}
    });
    [Fact]
    public Task ReadOrWriteFailureKeepsNavigationUsable()=>Ui(async()=>
    {
        var store=new Store{FailRead=true};
        var home=Home();var window=new MainWindow{DataContext=home,NavigationPreferenceStore=store};
        try
        {
            window.Show();await Pump();
            Assert.Contains("não será sobrescrito",home.OperationMessage);
            Group(window,"Tools").IsExpanded=true;Assert.Equal(0,store.Writes);
            store.FailRead=false;await window.LoadNavigationPreferencesAsync();
            store.FailWrite=true;
            Group(window,"Categories").IsExpanded=true;await window.PendingNavigationSave;
            Assert.Contains("Não foi possível salvar",home.OperationMessage);
            Assert.True(Group(window,"Categories").IsExpanded);
        }
        finally {window.Close();}
    });
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task AddingVideoConfirmsDestinationConflictAndPreservesDraft(bool approve)=>Ui(async()=>
    {
        var home=Home();home.SelectedLinkedVideoDestination=home.LinkedVideoDestinations.First(x=>x.Source==ContentSource.Health);
        home.LinkedVideoUrl="https://youtu.be/abcdefghijk";
        home.SelectProgram("Provai e Vede");
        var window=new MainWindow{DataContext=home};
        try
        {
            window.Show();await Pump();
            _=Dispatcher.CurrentDispatcher.BeginInvoke(()=>window.OwnedWindows.Cast<Window>().Single().DialogResult=approve);
            await window.OpenAddVideoAsync();
            Assert.Equal(approve,home.IsLinkedVideoWorkspace);
            Assert.Equal(approve?ContentSource.ProvaiEVede:ContentSource.Health,home.SelectedLinkedVideoDestination!.Source);
            Assert.Equal("https://youtu.be/abcdefghijk",home.LinkedVideoUrl);
        }
        finally {window.Close();}
    });
    [Fact]
    public Task AddingVideoOutsideAProgramKeepsTheDraftDestinationWithoutPrompt()=>Ui(async()=>
    {
        var home=Home();home.SelectedLinkedVideoDestination=home.LinkedVideoDestinations.First(x=>x.Source==ContentSource.Health);
        home.LinkedVideoUrl="https://youtu.be/abcdefghijk";home.SelectTimerWorkspace();
        var window=new MainWindow{DataContext=home};
        try
        {
            window.Show();await Pump();
            await window.OpenAddVideoAsync();
            Assert.True(home.IsLinkedVideoWorkspace);
            Assert.Equal(ContentSource.Health,home.SelectedLinkedVideoDestination!.Source);
            Assert.Equal("https://youtu.be/abcdefghijk",home.LinkedVideoUrl);
            Assert.Empty(window.OwnedWindows.Cast<Window>());
        }
        finally {window.Close();}
    });
}

using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Sinalo.App;
using Sinalo.App.ViewModels;
using Sinalo.Application.Configuration;
using Sinalo.Infrastructure;
using Sinalo.Application.Synchronization;
using Button = System.Windows.Controls.Button;
namespace Sinalo.Tests.EndToEnd;

[Collection(WpfInterfaceCollection.Name)]
public sealed class ClipboardSuggestionWorkflowTests
{
    private sealed class Metadata : ILinkedVideoService
    {
        public int Requests;
        public Task<LinkedVideo> InspectAsync(string url,CancellationToken token=default)
        {
            Requests++;
            return Task.FromResult(new LinkedVideo("abcdefghijk","Vídeo de teste",new Uri(url),
                new DateOnly(2026,1,1),[new("18",null,360,null)]));
        }
        public Task<Sinalo.Domain.ContentItem> DownloadAsync(LinkedVideoDownloadRequest request,
            IProgress<DownloadProgress>? progress=null,CancellationToken token=default) =>
            throw new InvalidOperationException("Accepting a suggestion must not download.");
    }
    private sealed class Preference : IClipboardSuggestionPreference
    {
        public bool Enabled, Fail;
        public Task<bool> LoadAsync(CancellationToken token=default) => Task.FromResult(Enabled);
        public Task SaveAsync(bool enabled,CancellationToken token=default)
        { if(Fail) throw new System.IO.IOException(); Enabled=enabled; return Task.CompletedTask; }
    }
    private sealed class Reader : IClipboardTextReader
    {
        public string? Text = "https://youtu.be/abcdefghijk";
        public int Reads;
        public bool Fail;
        public string? ReadText() { Reads++; if(Fail) throw new System.Runtime.InteropServices.COMException(); return Text; }
    }
    private static Task Ui(Func<Task> action)
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            var dispatcher = Dispatcher.CurrentDispatcher;
            dispatcher.BeginInvoke(async () =>
            {
                try { await action(); completion.SetResult(); }
                catch(Exception e) { completion.SetException(e); }
                finally { dispatcher.BeginInvokeShutdown(DispatcherPriority.Background); }
            });
            Dispatcher.Run();
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start();
        return completion.Task;
    }
    private static async Task Pump() => await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
    private sealed class Sources : ISinaloConfigurationService
    {
        public Task<IReadOnlyList<Sinalo.Application.Configuration.SourceConfiguration>> LoadSourcesAsync(CancellationToken token=default) =>
            Task.FromResult(Sinalo.Application.Configuration.OfficialContentPrograms.All);
        public Task SaveSourcesAsync(IReadOnlyList<Sinalo.Application.Configuration.SourceConfiguration> sources,CancellationToken token=default) => Task.CompletedTask;
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public Task SettingsApplyOnlyAfterSave(bool save) => Ui(async () =>
    {
        var preference=new Preference();
        var settings=new SettingsWindow(new Sources(),clipboardPreference:preference);
        _ = Dispatcher.CurrentDispatcher.BeginInvoke(async () =>
        {
            await Pump();
            ((System.Windows.Controls.CheckBox)settings.FindName("ClipboardSuggestionsEnabled")).IsChecked=true;
            if(save)
                ((Button)settings.FindName("SaveSettingsButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            else
            {
                _ = Dispatcher.CurrentDispatcher.BeginInvoke(() =>
                {
                    var dialog=settings.OwnedWindows.Cast<Window>().Single();
                    var grid=(Grid)dialog.Content;
                    grid.Children.OfType<WrapPanel>().Single().Children.OfType<Button>()
                        .Single(x=>(string)x.Content=="Descartar").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                });
                settings.Close();
            }
        });
        settings.ShowDialog();
        Assert.Equal(save,preference.Enabled);
        Assert.Equal(save,settings.Saved);
        await Pump();
    });
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public Task DraftRequiresConfirmation(bool approve) => Ui(async () =>
    {
        var preference=new Preference {Enabled=true};
        var reader=new Reader();
        var home=new HomeViewModel(new SaturdayWindowService(),new LocalSinaloPathService(),[]);
        home.LinkedVideoUrl="https://youtu.be/lmnopqrstuv";
        var window=new MainWindow {DataContext=home,ClipboardPreference=preference,ClipboardReader=reader};
        try
        {
            window.Show();window.Activate();await Pump();
            _ = Dispatcher.CurrentDispatcher.BeginInvoke(() =>
            {
                var dialog=window.OwnedWindows.Cast<Window>().Single();
                dialog.DialogResult=approve;
            });
            await window.AcceptClipboardSuggestionAsync();
            Assert.Equal(approve ? "https://www.youtube.com/watch?v=abcdefghijk" : "https://youtu.be/lmnopqrstuv",home.LinkedVideoUrl);
            Assert.False(home.CanQueueLinkedVideo);
        }
        finally {window.Close();}
    });
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task OptInBannerRoutesOnlyAfterAcceptanceAndPreservesDestination(bool dark) => Ui(async () =>
    {
        var preference = new Preference();
        var reader = new Reader();
        var metadata = new Metadata();
        var home = new HomeViewModel(new SaturdayWindowService(), new LocalSinaloPathService(), []);
        var destination = new LinkedVideoDestinationOption(Sinalo.Domain.ContentSource.Health, "Minha categoria", "custom-id");
        home.LinkedVideoDestinations.Add(destination); home.SelectedLinkedVideoDestination = destination;
        var window = new MainWindow { DataContext=home, ClipboardPreference=preference, ClipboardReader=reader, LinkedVideoService=metadata };
        SystemThemeService.ApplyToResources(window.Resources,dark);
        try
        {
            window.Show(); window.Activate(); await Pump();
            Assert.Equal(0,reader.Reads);
            preference.Enabled=true;
            await window.ReloadClipboardPreferenceAsync();
            window.CheckClipboardSuggestion();
            var banner=(Border)window.FindName("ClipboardSuggestionBanner");
            Assert.Equal(Visibility.Visible,banner.Visibility);
            Assert.Empty(home.LinkedVideoUrl);
            Assert.Equal(0,metadata.Requests);
            await window.AcceptClipboardSuggestionAsync();
            Assert.True(home.IsLinkedVideoWorkspace);
            Assert.Equal("https://www.youtube.com/watch?v=abcdefghijk",home.LinkedVideoUrl);
            Assert.Same(destination,home.SelectedLinkedVideoDestination);
            Assert.False(home.HasLinkedVideo);
            Assert.False(home.CanQueueLinkedVideo);
            using(var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(5)))
                while(home.IsInspectingLinkedVideo) await Task.Delay(10,deadline.Token);
            Assert.Equal(1,metadata.Requests);
            Assert.True(home.HasLinkedVideo);
            window.CheckClipboardSuggestion();
            Assert.Equal(Visibility.Collapsed,banner.Visibility);
            reader.Text="https://youtu.be/lmnopqrstuv";
            home.IsPresentationOpen=true; var reads=reader.Reads;
            window.CheckClipboardSuggestion(); Assert.Equal(reads,reader.Reads);
            home.IsPresentationOpen=false;
            window.CheckClipboardSuggestion(); Assert.Equal(Visibility.Visible,banner.Visibility);
            reader.Text="https://youtu.be/12345678901";
            await window.AcceptClipboardSuggestionAsync();
            Assert.Equal("https://www.youtube.com/watch?v=abcdefghijk",home.LinkedVideoUrl);
            reader.Fail=true; window.CheckClipboardSuggestion();
            Assert.Equal(Visibility.Collapsed,banner.Visibility);
        }
        finally { window.Close(); }
    });
    [Fact]
    public Task DisablePersistsAndFailureDoesNotClaimSuccess() => Ui(async () =>
    {
        var preference=new Preference { Enabled=true };
        var reader=new Reader();
        var home=new HomeViewModel(new SaturdayWindowService(),new LocalSinaloPathService(),[]);
        var window=new MainWindow { DataContext=home,ClipboardPreference=preference,ClipboardReader=reader };
        try
        {
            window.Show();window.Activate();await Pump();
            var banner=(Border)window.FindName("ClipboardSuggestionBanner");
            var buttons=((StackPanel)banner.Child).Children.OfType<WrapPanel>().Single().Children.OfType<Button>().ToArray();
            preference.Fail=true;
            buttons[2].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Pump();
            Assert.True(preference.Enabled);Assert.Contains("Não foi possível salvar",home.OperationMessage);
            preference.Fail=false;
            buttons[2].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Pump();
            Assert.False(preference.Enabled);Assert.Equal(Visibility.Collapsed,banner.Visibility);
            var reads=reader.Reads;window.CheckClipboardSuggestion();Assert.Equal(reads,reader.Reads);
        }
        finally { window.Close(); }
    });
}

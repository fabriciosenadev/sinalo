using Sinalo.App.ViewModels;
using Sinalo.Application.Synchronization;
using Sinalo.Domain;
using Sinalo.Infrastructure;

namespace Sinalo.Tests.Unit;

public sealed class LinkedVideoInspectionTests
{
    private const string First = "https://youtu.be/abcdefghijk";
    private const string Second = "https://youtu.be/lmnopqrstuv";
    private sealed class Service : ILinkedVideoService
    {
        public List<(string Url, CancellationToken Token)> Calls { get; } = [];
        public Func<string, CancellationToken, Task<LinkedVideo>> Inspect = (url, _) => Task.FromResult(Video(url));
        public Task<LinkedVideo> InspectAsync(string url, CancellationToken token=default)
        { Calls.Add((url,token)); return Inspect(url,token); }
        public Task<ContentItem> DownloadAsync(LinkedVideoDownloadRequest request,IProgress<DownloadProgress>? progress=null,CancellationToken token=default) =>
            throw new InvalidOperationException("Metadata must never download media.");
    }
    private static LinkedVideo Video(string url) => new(ClipboardVideoSuggestion.VideoId(url)!,url,new Uri(url),new DateOnly(2026,1,1),[new("18",null,360,null)]);
    private static HomeViewModel Home() => new(new SaturdayWindowService(),new LocalSinaloPathService(),[]);
    private static async Task Until(Func<bool> done)
    {
        using var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(5));
        while(!done()) await Task.Delay(5,deadline.Token);
    }
    [Fact]
    public async Task AutomaticDebounceUsesLatestUrlAndPreservesCategory()
    {
        var home=Home();var service=new Service();
        using var coordinator=new LinkedVideoInspectionCoordinator(home,service){Delay=TimeSpan.FromMilliseconds(20)};
        var destination=home.LinkedVideoDestinations[0];home.SelectedLinkedVideoDestination=destination;
        home.SelectLinkedVideoWorkspace();
        home.LinkedVideoUrl="invalid";Assert.Empty(service.Calls);
        home.LinkedVideoUrl=First;home.LinkedVideoUrl=Second;
        var pending=coordinator.Completion;
        Assert.True(home.IsInspectingLinkedVideo);
        Assert.Same(pending,coordinator.RetryAsync());
        await pending;
        Assert.Equal(Second,Assert.Single(service.Calls).Url);
        Assert.Equal(Second,home.LinkedVideoTitle);
        Assert.Same(destination,home.SelectedLinkedVideoDestination);
        Assert.False(home.IsInspectingLinkedVideo);
        // Explicit click after completion can refresh, without changing destination.
        await coordinator.RetryAsync();Assert.Equal(2,service.Calls.Count);
    }
    [Fact]
    public async Task LateOldResponseAndErrorsNeverReplaceTheCurrentLink()
    {
        var home=Home();var service=new Service();
        var old=new TaskCompletionSource<LinkedVideo>(TaskCreationOptions.RunContinuationsAsynchronously);
        service.Inspect=(url,_)=>url==First?old.Task:Task.FromResult(Video(url));
        using var coordinator=new LinkedVideoInspectionCoordinator(home,service){Delay=TimeSpan.Zero};
        home.SelectLinkedVideoWorkspace();home.LinkedVideoUrl=First;
        var first=coordinator.Completion;
        await Until(()=>service.Calls.Count==1);
        home.LinkedVideoUrl=Second;await coordinator.Completion;
        Assert.True(service.Calls[0].Token.IsCancellationRequested);
        old.SetResult(Video(First));await first;
        Assert.Equal(Second,home.LinkedVideoTitle);
        service.Inspect=(_,_)=>throw new System.IO.IOException("sensitive raw output");
        await coordinator.RetryAsync();
        Assert.False(home.HasLinkedVideo);
        Assert.Contains("Consultar novamente",home.LinkedVideoStatus);
        Assert.DoesNotContain("sensitive",home.LinkedVideoStatus);
        service.Inspect=(url,_)=>Task.FromResult(Video(url));
        await coordinator.RetryAsync();Assert.True(home.HasLinkedVideo);
    }
    [Fact]
    public async Task LeavingOrClosingCancelsAndInvalidInputDoesNotConsult()
    {
        var home=Home();var service=new Service();
        var coordinator=new LinkedVideoInspectionCoordinator(home,service){Delay=TimeSpan.FromMilliseconds(20)};
        home.LinkedVideoUrl=First;
        Assert.Empty(service.Calls);
        home.SelectLinkedVideoWorkspace();var pending=coordinator.Completion;
        home.SelectGeneralLibraryWorkspace();await pending;
        Assert.Empty(service.Calls);Assert.False(home.IsInspectingLinkedVideo);
        home.SelectLinkedVideoWorkspace();pending=coordinator.Completion;
        coordinator.Dispose();await pending;
        Assert.Empty(service.Calls);
        await coordinator.RetryAsync();
        home.LinkedVideoUrl=Second;
        Assert.Empty(service.Calls);
    }
    [Fact]
    public async Task EmptyOrInvalidAndExistingResultsDoNotTriggerAutomaticRetries()
    {
        var home=Home();var service=new Service();
        using var coordinator=new LinkedVideoInspectionCoordinator(home,service){Delay=TimeSpan.Zero};
        home.SelectLinkedVideoWorkspace();
        foreach(var url in new[]{"","https://youtube.com/@canal","https://evil.test/watch?v=abcdefghijk"})
        {
            home.LinkedVideoUrl=url;await coordinator.RetryAsync();Assert.Empty(service.Calls);
        }
        home.LinkedVideoUrl=First;await coordinator.Completion;
        home.SelectGeneralLibraryWorkspace();home.SelectLinkedVideoWorkspace();
        Assert.Single(service.Calls);Assert.True(home.HasLinkedVideo);
    }
}

using System.IO;
using System.Text.Json;
using Sinalo.Application.Configuration;
using Sinalo.Infrastructure;
namespace Sinalo.Tests.Integration;

public sealed class NavigationPreferenceTests
{
    [Fact]
    public async Task DefaultsRoundTripQueuedWritesAndOtherPreferencesArePreserved()
    {
        var root=Path.Combine(Path.GetTempPath(),"Sinalo-navigation-"+Guid.NewGuid().ToString("N"));
        try
        {
            var paths=new LocalSinaloPathService(rootPath:root);
            var store=new NavigationPreferenceStore(paths);
            Assert.Equal(new NavigationPreferences(),await store.LoadAsync());
            var clipboard=new ClipboardSuggestionPreference(paths);
            await clipboard.SaveAsync(true);
            await Task.WhenAll(Enumerable.Range(0,30).Select(i=>store.SaveAsync(new(i%2==0,true,i%3==0,true))));
            var last=new NavigationPreferences(false,true,false,true);
            await store.SaveAsync(last);
            Assert.Equal(last,await new NavigationPreferenceStore(paths).LoadAsync());
            Assert.True(await clipboard.LoadAsync());
            Assert.Empty(Directory.GetFiles(paths.GetPaths().DataPath,"*.tmp"));
            var file=Path.Combine(paths.GetPaths().DataPath,"navigation-preferences.json");
            await File.WriteAllTextAsync(file,"{\"UnknownFutureGroup\":true}");
            Assert.Equal(new NavigationPreferences(),await store.LoadAsync());
            await File.WriteAllTextAsync(file,"{invalid");
            await Assert.ThrowsAsync<JsonException>(()=>store.LoadAsync());
            Assert.Equal("{invalid",await File.ReadAllTextAsync(file));
        }
        finally {if(Directory.Exists(root))Directory.Delete(root,true);}
    }
    [Fact]
    public async Task CancelledWritesPreserveExistingPreferences()
    {
        var root=Path.Combine(Path.GetTempPath(),"Sinalo-navigation-"+Guid.NewGuid().ToString("N"));
        try
        {
            var store=new NavigationPreferenceStore(new LocalSinaloPathService(rootPath:root));
            await store.SaveAsync(new(false,true,true,false));
            using var cancellation=new CancellationTokenSource();cancellation.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>store.SaveAsync(new(),cancellation.Token));
            Assert.Equal(new NavigationPreferences(false,true,true,false),await store.LoadAsync());
        }
        finally {if(Directory.Exists(root))Directory.Delete(root,true);}
    }
}

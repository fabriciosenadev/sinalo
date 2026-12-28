using System.IO;
using System.Text.Json;
using Sinalo.Infrastructure;
namespace Sinalo.Tests.Integration;
public sealed class ClipboardPreferenceTests
{
    [Fact]
    public async Task PersistsOptInWithoutChangingOtherSettingsAndRejectsCorruption()
    {
        var root = Path.Combine(Path.GetTempPath(), "Sinalo-clipboard-" + Guid.NewGuid().ToString("N"));
        try
        {
            var paths = new LocalSinaloPathService(rootPath: root);
            var service = new ClipboardSuggestionPreference(paths);
            Assert.False(await service.LoadAsync());
            await service.SaveAsync(true);
            Assert.True(await new ClipboardSuggestionPreference(paths).LoadAsync());
            var sentinel = Path.Combine(paths.GetPaths().DataPath, "unrelated.json");
            await File.WriteAllTextAsync(sentinel, "preserve");
            await service.SaveAsync(false);
            Assert.False(await service.LoadAsync());
            Assert.Equal("preserve", await File.ReadAllTextAsync(sentinel));
            Assert.Empty(Directory.GetFiles(paths.GetPaths().DataPath, "*.tmp"));
            using var canceled = new CancellationTokenSource(); canceled.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.SaveAsync(true, canceled.Token));
            Assert.False(await service.LoadAsync());
            await File.WriteAllTextAsync(Path.Combine(paths.GetPaths().DataPath, "clipboard-suggestions.json"), "{invalid");
            await Assert.ThrowsAsync<JsonException>(() => service.LoadAsync());
        }
        finally { if(Directory.Exists(root)) Directory.Delete(root, true); }
    }
}

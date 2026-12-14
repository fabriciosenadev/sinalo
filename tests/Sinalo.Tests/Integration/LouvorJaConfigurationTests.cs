using System.IO;
using System.Net.Http;
using System.Text.Json;
using Sinalo.Application.LouvorJa;
using Sinalo.App.ViewModels;
using Sinalo.Infrastructure;
using Sinalo.Infrastructure.LouvorJa;
namespace Sinalo.Tests.Integration;

public sealed class LouvorJaConfigurationTests
{
    [Theory]
    [InlineData(LouvorJaExecutable.LegacyName)]
    [InlineData(LouvorJaExecutable.FluteName)]
    public async Task Configuration_RoundTripsSeparatelyWithoutLaunchingOrOverwritingOnInvalidInput(string executableName)
    {
        var root = Path.Combine(Path.GetTempPath(), "Sinalo-LouvorJA-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var paths = new LocalSinaloPathService(rootPath: root);
            var store = new LouvorJaConfigurationStore(paths);
            Assert.Null(await store.LoadAsync());
            var executable = Path.Combine(root, executableName);
            await File.WriteAllTextAsync(executable, "Test fixture, never executed.");
            var saved = new LouvorJaConfiguration(executable, 7777);
            await store.SaveAsync(saved); Assert.Equal(saved, await store.LoadAsync());
            await Assert.ThrowsAsync<ArgumentException>(() => store.SaveAsync(saved with { Port = 0 }));
            await Assert.ThrowsAsync<FileNotFoundException>(() => store.SaveAsync(saved with { ExecutablePath = Path.Combine(root, "outro.exe") }));
            Assert.Equal(saved, await store.LoadAsync());
            Assert.Empty(Directory.GetFiles(paths.GetPaths().DataPath, "*.tmp"));
            using var http = new HttpClient(new LouvorJaMockHandler()) { BaseAddress = new Uri("http://test.invalid/") };
            var client = new LouvorJaHttpClient(http);
            using var vm = new LouvorJaIntegrationViewModel(_ => client, (_, _) => throw new InvalidOperationException("Must never launch"), configurationStore: store);
            await vm.LoadConfigurationAsync(); Assert.Equal(executable, vm.ExecutablePath); Assert.Equal("7777", vm.PortText); Assert.False(vm.IsConnected);
            vm.PortText = "8888"; await vm.SaveConfigurationCommand.ExecuteAsync(null);
            Assert.Equal(8888, (await store.LoadAsync())!.Port);
            vm.RestoreDefaultPathCommand.Execute(null); Assert.Equal(LouvorJaApplicationLauncher.DefaultExecutable, vm.ExecutablePath);
            Assert.Equal(executable, (await store.LoadAsync())!.ExecutablePath); // restore requires explicit save
            vm.PortText = "inválido"; await vm.SaveConfigurationCommand.ExecuteAsync(null); Assert.Contains("numérica", vm.Message);
            var file = Path.Combine(paths.GetPaths().DataPath, "louvor-ja-integration.json");
            await File.WriteAllTextAsync(file, "{corrompido"); await Assert.ThrowsAsync<JsonException>(() => store.LoadAsync());
            await File.WriteAllTextAsync(file, "null"); await Assert.ThrowsAsync<InvalidDataException>(() => store.LoadAsync());
            await File.WriteAllTextAsync(file, JsonSerializer.Serialize(saved with { Port = -1 })); await Assert.ThrowsAsync<InvalidDataException>(() => store.LoadAsync());
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void DefaultExecutable_BelongsToCurrentUserNotDeveloper()
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Louvor JA");
        var flute = Path.Combine(folder, LouvorJaExecutable.FluteName);
        var legacy = Path.Combine(folder, LouvorJaExecutable.LegacyName);
        Assert.Equal(!File.Exists(flute) && File.Exists(legacy) ? legacy : flute, LouvorJaApplicationLauncher.DefaultExecutable);
    }

    [Theory]
    [InlineData(LouvorJaExecutable.LegacyName, true, true, false, false)]
    [InlineData(LouvorJaExecutable.LegacyName, true, false, false, false)]
    [InlineData(LouvorJaExecutable.LegacyName, false, true, false, true)]
    [InlineData(LouvorJaExecutable.LegacyName, false, false, true, false)]
    [InlineData(LouvorJaExecutable.LegacyName, false, false, false, false)]
    [InlineData(LouvorJaExecutable.FluteName, true, true, false, false)]
    [InlineData(LouvorJaExecutable.FluteName, true, false, false, false)]
    [InlineData("Outro aplicativo.exe", true, true, false, false)]
    public async Task ConnectionLoad_MigratesOnlyMissingLegacyWithSameFolderReplacement(
        string savedName, bool hasLegacy, bool hasFlute, bool hasFluteElsewhere, bool shouldMigrate)
    {
        var root = Path.Combine(Path.GetTempPath(), "Sinalo-Flute-Upgrade-" + Guid.NewGuid().ToString("N"));
        var install = Directory.CreateDirectory(Path.Combine(root, "Pasta personalizada")).FullName;
        try
        {
            var paths = new LocalSinaloPathService(rootPath: root);
            var store = new LouvorJaConfigurationStore(paths);
            var legacy = Path.Combine(install, LouvorJaExecutable.LegacyName);
            var flute = Path.Combine(install, LouvorJaExecutable.FluteName);
            if (hasLegacy) await File.WriteAllTextAsync(legacy, "Test fixture");
            if (hasFlute) await File.WriteAllTextAsync(flute, "Test fixture");
            if (hasFluteElsewhere) await File.WriteAllTextAsync(Path.Combine(root, LouvorJaExecutable.FluteName), "Test fixture");
            var original = new LouvorJaConfiguration(Path.Combine(install, savedName), 7788, Enabled: true);
            Directory.CreateDirectory(paths.GetPaths().DataPath);
            var configurationPath = Path.Combine(paths.GetPaths().DataPath, "louvor-ja-integration.json");
            var originalJson = JsonSerializer.Serialize(original, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(configurationPath, originalJson);
            Assert.Equal(original, await store.LoadAsync()); // Reading the opt-in alone never writes.

            var expected = shouldMigrate ? original with { ExecutablePath = flute } : original;
            Assert.Equal((expected, shouldMigrate), await store.LoadForConnectionAsync());
            Assert.Equal(expected, await store.LoadAsync());
            if (!shouldMigrate) Assert.Equal(originalJson, await File.ReadAllTextAsync(configurationPath));
            Assert.Equal((expected, false), await store.LoadForConnectionAsync());
        }
        finally { Directory.Delete(root, true); }
    }
}

using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Sinalo.Application.Playback;
using Sinalo.Infrastructure;

namespace Sinalo.Tests.Integration;

public sealed class MpvControllerTests
{
    [Fact]
    public async Task WarmPlayerOpensFirstVideoOnSelectedOutputAndCanChangeOutputWithoutRestart()
    {
        var screens = await new MonitorService().GetOutputsAsync();
        var first = screens.FirstOrDefault(screen => !screen.IsPrimary) ?? screens[0];
        var second = screens.FirstOrDefault(screen => screen.IsPrimary) ?? first;
        using var video = await PlaybackVideoFixture.CreateAsync();
        await using var player = new MpvPlaybackLauncher();
        await player.WarmAsync();
        var pid = player.ProcessId!.Value;
        foreach (var output in new[] { first, second, first })
        {
            var result = await player.LaunchAsync(video.Path, new(output));
            Assert.True(result.Started, result.Message);
            Assert.Equal(pid, player.ProcessId);
            var host = FindVisibleHost(pid);
            Assert.NotEqual(IntPtr.Zero, host);
            Assert.Equal(output.MonitorKey, System.Windows.Forms.Screen.FromHandle(host).DeviceName);
            Assert.True((await player.StopMediaAsync()).Succeeded);
        }

        var missing = first with { MonitorKey = "missing-monitor" };
        var rejected = await player.LaunchAsync(video.Path, new(missing));
        Assert.False(rejected.Started);
        Assert.False(rejected.AllowsFallback);
        Assert.Contains("não está disponível", rejected.Message);
        Assert.Equal(IntPtr.Zero, FindVisibleHost(pid));

        if (first.MonitorKey != second.MonitorKey)
        {
            var ended = new TaskCompletionSource<PlaybackSnapshot>(TaskCreationOptions.RunContinuationsAsynchronously);
            player.Ended += snapshot => ended.TrySetResult(snapshot);
            Assert.True((await player.LaunchAsync(video.Path, new(first))).Started);
            var host = FindVisibleHost(pid);
            Assert.NotEqual(IntPtr.Zero, host);
            // Simulate the OS displacing the projection after a topology change,
            // without altering the operator's actual display configuration.
            Assert.True(SetWindowPos(host, IntPtr.Zero, second.BoundsX, second.BoundsY, 0, 0, 0x0001 | 0x0004 | 0x0010));
            var stopped = await ended.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Equal(PlaybackEndReason.Error, stopped.EndReason);
            Assert.Null(player.ProcessId);
            Assert.Equal(IntPtr.Zero, FindVisibleHost(pid));
        }
    }

    private static IntPtr FindVisibleHost(int mpvPid)
    {
        var host = IntPtr.Zero;
        EnumWindows((candidate, _) =>
        {
            if (!IsWindowVisible(candidate)) return true;
            EnumChildWindows(candidate, (child, _) =>
            {
                GetWindowThreadProcessId(child, out var pid);
                if (pid != (uint)mpvPid) return true;
                host = candidate;
                return false;
            }, IntPtr.Zero);
            return host == IntPtr.Zero;
        }, IntPtr.Zero);
        return host;
    }

    private delegate bool WindowCallback(IntPtr window, IntPtr data);
    [DllImport("user32.dll")] private static extern bool EnumWindows(WindowCallback callback, IntPtr data);
    [DllImport("user32.dll")] private static extern bool EnumChildWindows(IntPtr parent, WindowCallback callback, IntPtr data);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr window);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
    [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);

    [Fact]
    public async Task FailedWarmupDoesNotConsumeThreeLaunchAttemptsBeforeFallback()
    {
        await using var player = new MpvPlaybackLauncher(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "mpv.exe"));
        await Assert.ThrowsAsync<FileNotFoundException>(() => player.WarmAsync());
        var failures = 0;
        player.Changed += snapshot => { if (snapshot.State == PlaybackState.Failed) failures++; };
        var fallback = new StartupFallbackProbe(() =>
        {
            Assert.Equal(3, failures);
            Assert.Null(player.ProcessId);
        });
        using var launcher = new FallbackPlaybackLauncher(player, fallback);
        var result = await launcher.LaunchAsync("video.mp4", new(1));
        Assert.Equal(3, failures); Assert.Equal(1, fallback.Calls);
        Assert.True(result.Started); Assert.Equal("VLC", result.PlayerName);
    }

    private sealed class StartupFallbackProbe(Action beforeLaunch) : IPlaybackLauncher
    {
        public int Calls { get; private set; }
        public Task<PlaybackLaunchResult> LaunchAsync(string filePath, PlaybackLaunchOptions options, CancellationToken cancellationToken = default)
        {
            beforeLaunch(); Calls++;
            return Task.FromResult(new PlaybackLaunchResult(true, "VLC", "Contingência de teste, sem abrir player externo."));
        }
    }

    [Fact]
    public async Task ControlsConfirmedPlaybackAndReusesProcessWithoutActivityGap()
    {
        using var video = await PlaybackVideoFixture.CreateAsync();
        await using var player = new MpvPlaybackLauncher();
        var reasons = new List<PlaybackEndReason?>();
        var activity = new List<bool>();
        player.Ended += snapshot => { lock (reasons) reasons.Add(snapshot.EndReason); };
        player.PlaybackActivityChanged += active => { lock (activity) activity.Add(active); };
        Assert.True((await player.LaunchAsync(video.Path, new(1) { ContentId = "a", Title = "Primeiro" })).Started);
        var process = player.ProcessId;
        Assert.Equal("Primeiro", player.Current.Title);
        Assert.True(player.Current.DurationSeconds > 0);
        Assert.True((await player.SetPausedAsync(true)).Succeeded);
        Assert.Equal(PlaybackState.Paused, player.Current.State);
        Assert.True((await player.SeekAsync(2)).Succeeded);
        Assert.Equal(PlaybackState.Paused, player.Current.State);
        Assert.InRange(player.Current.PositionSeconds, 1.5, 2.5);
        Assert.True((await player.SetVolumeAsync(35)).Succeeded);
        Assert.Equal(35, player.Current.Volume);
        Assert.True((await player.SetMutedAsync(true)).Succeeded);
        Assert.True(player.Current.IsMuted);
        Assert.True((await player.RestartAsync()).Succeeded);
        Assert.Equal(PlaybackState.Playing, player.Current.State);
        Assert.True((await player.LaunchAsync(video.Path, new(1) { ContentId = "b", Title = "Segundo" })).Started);
        Assert.Equal(process, player.ProcessId);
        Assert.Equal("b", player.Current.ContentId);
        Assert.Equal(35, player.Current.Volume);
        Assert.True(player.Current.IsMuted);
        Assert.True((await player.StopMediaAsync()).Succeeded);
        Assert.Equal(PlaybackState.Ended, player.Current.State);
        Assert.Equal(PlaybackEndReason.Stopped, player.Current.EndReason);
        Assert.Equal(process, player.ProcessId);
        Assert.Equal(new PlaybackEndReason?[] { PlaybackEndReason.Replaced, PlaybackEndReason.Stopped }, reasons);
        Assert.Equal(new[] { true, false }, activity);
        Assert.False((await player.SetPausedAsync(false)).Succeeded);
    }

    [Fact]
    public async Task NaturalEndIsDifferentFromExternalCloseAndPlayerRecovers()
    {
        using var video = await PlaybackVideoFixture.CreateAsync(3);
        await using var player = new MpvPlaybackLauncher();
        var natural = new TaskCompletionSource<PlaybackSnapshot>(TaskCreationOptions.RunContinuationsAsynchronously);
        player.Ended += snapshot => natural.TrySetResult(snapshot);
        Assert.True((await player.LaunchAsync(video.Path, new(1))).Started);
        Assert.Equal(PlaybackEndReason.Natural, (await natural.Task.WaitAsync(TimeSpan.FromSeconds(8))).EndReason);
        var closed = new TaskCompletionSource<PlaybackSnapshot>(TaskCreationOptions.RunContinuationsAsynchronously);
        player.Ended += snapshot => closed.TrySetResult(snapshot);
        Assert.True((await player.LaunchAsync(video.Path, new(1))).Started);
        using (var process = Process.GetProcessById(player.ProcessId!.Value)) { process.Kill(); await process.WaitForExitAsync(); }
        Assert.Equal(PlaybackEndReason.ExternalClosed, (await closed.Task.WaitAsync(TimeSpan.FromSeconds(5))).EndReason);
        Assert.False(player.Current.IsActive);
        Assert.True((await player.LaunchAsync(video.Path, new(1))).Started);
        await player.DisposeAsync();
        Assert.Null(player.ProcessId);
        Assert.Equal(PlaybackEndReason.ApplicationShutdown, player.Current.EndReason);
    }

    [Fact]
    public async Task InvalidFileIsRejectedWithoutFallbackOrFalseSuccess()
    {
        var file = Path.Combine(Path.GetTempPath(), $"sinalo-bad-{Guid.NewGuid():N}.mp4");
        await File.WriteAllBytesAsync(file, [1, 2, 3]);
        try
        {
            await using var player = new MpvPlaybackLauncher();
            var result = await player.LaunchAsync(file, new(1));
            Assert.False(result.Started);
            Assert.False(result.AllowsFallback);
            Assert.Equal(PlaybackState.Failed, player.Current.State);
            Assert.Null(player.ProcessId);
        }
        finally { File.Delete(file); }
    }

    [Fact]
    public async Task RejectsInvalidControlValuesAndClampsVolume()
    {
        using var video = await PlaybackVideoFixture.CreateAsync();
        await using var player = new MpvPlaybackLauncher();
        Assert.True((await player.LaunchAsync(video.Path, new(1))).Started);
        Assert.False((await player.SeekAsync(double.NaN)).Succeeded);
        Assert.False((await player.SetVolumeAsync(double.PositiveInfinity)).Succeeded);
        Assert.True((await player.SetVolumeAsync(200)).Succeeded);
        Assert.Equal(100, player.Current.Volume);
        Assert.True((await player.SetVolumeAsync(-1)).Succeeded);
        Assert.Equal(0, player.Current.Volume);
        Assert.True((await player.SetPausedAsync(false)).Succeeded);
        Assert.True((await player.SetMutedAsync(false)).Succeeded);
        await player.StopMediaAsync();
    }
}

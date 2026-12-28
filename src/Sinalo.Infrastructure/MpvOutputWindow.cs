using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Sinalo.Application.Playback;

namespace Sinalo.Infrastructure;

// Owns the native parent of the MPV child on a dedicated STA. Sinalo's
// synchronous application shutdown never waits for its own WPF dispatcher.
internal sealed class MpvOutputWindow : IAsyncDisposable
{
    private readonly TaskCompletionSource<Host> _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private IntPtr _handle;

    public MpvOutputWindow()
    {
        var thread = new Thread(() =>
        {
            try
            {
                using var host = new Host();
                _handle = host.Handle; // Create the HWND, without showing the form.
                _ready.SetResult(host);
                System.Windows.Forms.Application.Run();
            }
            catch (Exception error) { _ready.TrySetException(error); }
        }) { IsBackground = true, Name = "Sinalo video output" };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
    }

    public async Task<IntPtr> GetHandleAsync()
    {
        await _ready.Task.ConfigureAwait(false);
        return _handle;
    }
    public Task PrepareAsync(PlaybackLaunchOptions options) => InvokeAsync(host => host.Prepare(options));
    public async Task RevealAsync(int playerId, Action outputLost, CancellationToken token)
    {
        var until = Environment.TickCount64 + 2_000;
        bool shown;
        do
        {
            token.ThrowIfCancellationRequested();
            shown = false;
            await InvokeAsync(host => shown = host.TryReveal(playerId, outputLost, token)).ConfigureAwait(false);
            if (shown) return;
            await Task.Delay(25, token).ConfigureAwait(false);
        } while (Environment.TickCount64 < until);
        throw new InvalidOperationException("O MPV não confirmou a janela de projeção na tela configurada.");
    }
    public Task HideAsync() => InvokeAsync(host => host.HideOutput());

    private async Task InvokeAsync(Action<Host> action)
    {
        var host = await _ready.Task.ConfigureAwait(false);
        var operation = host.InvokeAsync(() => action(host));
        await operation.ConfigureAwait(false);
    }

    public async ValueTask DisposeAsync()
    {
        if (_ready.Task.IsFaulted) return;
        await InvokeAsync(_ => System.Windows.Forms.Application.ExitThread()).ConfigureAwait(false);
    }

    private sealed class Host : Form
    {
        private readonly System.Windows.Forms.Timer _watch = new() { Interval = 100 };
        private string? _device;
        private Rectangle _bounds;
        private Action? _outputLost;

        public Host()
        {
            Text = "Sinalo Player";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Black;
            _watch.Tick += (_, _) => VerifyVisibleOutput();
        }

        protected override bool ShowWithoutActivation => true;

        public void Prepare(PlaybackLaunchOptions options)
        {
            HideOutput();
            var screens = Screen.AllScreens;
            var key = options.MonitorKey;
            var screen = !string.IsNullOrWhiteSpace(key)
                ? screens.FirstOrDefault(candidate => string.Equals(candidate.DeviceName, key, StringComparison.OrdinalIgnoreCase))
                : screens.ElementAtOrDefault(options.PlayerScreenIndex);
            if (screen is null) throw new InvalidOperationException("A tela configurada não está disponível.");

            _device = screen.DeviceName;
            _bounds = screen.Bounds;
            TopMost = true;
            if (!SetWindowPos(Handle, new IntPtr(-1), _bounds.X, _bounds.Y, _bounds.Width, _bounds.Height, 0x0010 | 0x0200)
                || !IsOnSelectedOutput())
                throw new InvalidOperationException("Não foi possível posicionar a janela na tela configurada.");
        }

        public bool TryReveal(int playerId, Action outputLost, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (!IsOnSelectedOutput()) throw new InvalidOperationException("A tela de saída mudou antes da reprodução.");
            var attached = false;
            EnumChildWindows(Handle, (child, _) =>
            {
                GetWindowThreadProcessId(child, out var processId);
                attached = processId == (uint)playerId;
                return !attached;
            }, IntPtr.Zero);
            if (!attached) return false;
            if (!IsOnSelectedOutput()) throw new InvalidOperationException("A tela de saída mudou antes da reprodução.");

            _outputLost = outputLost;
            Show();
            if (!Visible || !IsOnSelectedOutput())
            {
                HideOutput();
                throw new InvalidOperationException("A tela de saída mudou antes da reprodução.");
            }
            _watch.Start();
            return true;
        }

        public void HideOutput()
        {
            _watch.Stop();
            _outputLost = null;
            Hide();
        }

        private bool IsOnSelectedOutput()
        {
            var screen = Screen.FromHandle(Handle);
            return string.Equals(screen.DeviceName, _device, StringComparison.OrdinalIgnoreCase)
                && screen.Bounds == _bounds && GetWindowRect(Handle, out var rect)
                && rect.Left == _bounds.Left && rect.Top == _bounds.Top
                && rect.Right == _bounds.Right && rect.Bottom == _bounds.Bottom;
        }

        private void VerifyVisibleOutput()
        {
            if (_outputLost is not { } lost || IsOnSelectedOutput()) return;
            HideOutput();
            lost();
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            // WM_DISPLAYCHANGE / WM_WINDOWPOSCHANGED. The timer also covers
            // driver changes not delivered to this particular window.
            if (m.Msg is 0x007E or 0x0047) VerifyVisibleOutput();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && _outputLost is { } close)
            {
                e.Cancel = true;
                HideOutput();
                close();
            }
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _watch.Dispose();
            base.Dispose(disposing);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect { public int Left, Top, Right, Bottom; }
    private delegate bool EnumChildCallback(IntPtr window, IntPtr parameter);
    [DllImport("user32.dll")] private static extern bool EnumChildWindows(IntPtr parent, EnumChildCallback callback, IntPtr parameter);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr window, out NativeRect rect);
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width, int height, uint flags);
}

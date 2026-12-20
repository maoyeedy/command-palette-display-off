using System;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using Xunit;

namespace DisplayOffExtension.Tests;

public sealed class TurnOffDisplaysCommandTests
{
    private sealed class FakeSettings : IDisplayOffSettings
    {
        public int DelayMs { get; set; } = 500;
    }

    private sealed class FakeSleeper : ISleeper
    {
        public TimeSpan TotalSlept;

        public void Sleep(TimeSpan duration) => TotalSlept += duration;
    }

    private sealed class FakeNative : IDisplayPowerNative
    {
        public IntPtr ShellWindow = new(1234);
        public IntPtr ForegroundWindow = new(42);

        // The palette stays visible until this many visibility checks have passed.
        public int HideAfterChecks = int.MaxValue;
        public int VisibilityCheckCount;

        public DisplayOffSendResult SendResult = new(DisplayOffSendStatus.Sent, 0);
        public int SendCallCount;

        public IntPtr FindShellWindow() => ShellWindow;

        public IntPtr GetForegroundWindow() => ForegroundWindow;

        public bool IsWindowVisible(IntPtr hwnd)
        {
            VisibilityCheckCount++;
            return VisibilityCheckCount <= HideAfterChecks;
        }

        public DisplayOffSendResult SendMonitorPowerOff(IntPtr shellWindow)
        {
            SendCallCount++;
            return SendResult;
        }
    }

    private static (ICommandResult Result, FakeNative Native, FakeSleeper Sleeper) Invoke(
        int delayMs,
        Action<FakeNative>? setup = null
    )
    {
        var settings = new FakeSettings { DelayMs = delayMs };
        var native = new FakeNative();
        setup?.Invoke(native);
        var sleeper = new FakeSleeper();
        var command = new TurnOffDisplaysCommand(settings, native, sleeper);

        var result = command.Invoke();
        return (result, native, sleeper);
    }

    [Fact]
    public void Success_sends_once_and_toasts_the_contract_wording()
    {
        var (result, native, _) = Invoke(0);

        Assert.Equal(1, native.SendCallCount);
        Assert.Equal(CommandResultKind.ShowToast, result.Kind);
        var toast = Assert.IsType<ToastArgs>(result.Args);
        Assert.Equal("Display-off requested", toast.Message);
    }

    [Fact]
    public void Dismissing_the_palette_during_the_delay_cancels_before_the_send()
    {
        var (result, native, sleeper) = Invoke(500, n => n.HideAfterChecks = 2);

        Assert.Equal(0, native.SendCallCount);
        Assert.Equal(CommandResultKind.KeepOpen, result.Kind);
        Assert.Equal(TimeSpan.FromMilliseconds(50), sleeper.TotalSlept);
    }

    [Fact]
    public void No_foreground_window_means_no_cancellation_and_the_send_proceeds()
    {
        var (result, native, _) = Invoke(500, n => n.ForegroundWindow = IntPtr.Zero);

        Assert.Equal(1, native.SendCallCount);
        Assert.Equal(CommandResultKind.ShowToast, result.Kind);
    }

    [Fact]
    public void Failure_wording_states_the_actual_failure()
    {
        var (result, native, _) = Invoke(0, n =>
            n.SendResult = new DisplayOffSendResult(DisplayOffSendStatus.Failed, 5)
        );

        Assert.Equal(1, native.SendCallCount);
        var toast = Assert.IsType<ToastArgs>(result.Args);
        Assert.Contains("Win32 error 5", toast.Message);
    }

    [Fact]
    public void Missing_shell_is_reported_and_nothing_is_sent()
    {
        var (result, native, _) = Invoke(0, n => n.ShellWindow = IntPtr.Zero);

        Assert.Equal(0, native.SendCallCount);
        var toast = Assert.IsType<ToastArgs>(result.Args);
        Assert.Contains("Progman", toast.Message);
    }
}

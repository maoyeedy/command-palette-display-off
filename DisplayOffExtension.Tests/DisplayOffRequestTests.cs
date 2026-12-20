using System;
using Xunit;

namespace DisplayOffExtension.Tests;

public sealed class DisplayOffRequestTests
{
    private sealed class FakeNative : IDisplayPowerNative
    {
        public IntPtr ShellWindow = new(1234);
        public DisplayOffSendResult SendResult = new(DisplayOffSendStatus.Sent, 0);
        public int SendCallCount;
        public IntPtr LastSendWindow;

        public IntPtr FindShellWindow() => ShellWindow;

        public IntPtr GetForegroundWindow() => IntPtr.Zero;

        public bool IsWindowVisible(IntPtr hwnd) => true;

        public DisplayOffSendResult SendMonitorPowerOff(IntPtr shellWindow)
        {
            SendCallCount++;
            LastSendWindow = shellWindow;
            return SendResult;
        }
    }

    [Fact]
    public void Missing_shell_window_is_a_visible_error_and_sends_nothing()
    {
        var native = new FakeNative { ShellWindow = IntPtr.Zero };

        var result = DisplayOffRequest.Send(native);

        Assert.Equal(DisplayOffResultKind.ShellNotFound, result.Kind);
        Assert.Contains("Progman", result.Message);
        Assert.Equal(0, native.SendCallCount);
    }

    [Fact]
    public void Timeout_with_error_zero_is_no_response_not_error_zero()
    {
        var native = new FakeNative
        {
            SendResult = new DisplayOffSendResult(DisplayOffSendStatus.NoResponse, 0),
        };

        var result = DisplayOffRequest.Send(native);

        Assert.Equal(DisplayOffResultKind.NoResponse, result.Kind);
        Assert.Contains("did not respond", result.Message);
        Assert.DoesNotContain("error 0", result.Message);
        Assert.Equal(1, native.SendCallCount);
    }

    [Fact]
    public void A_meaningful_win32_error_is_stated_in_the_message()
    {
        var native = new FakeNative
        {
            SendResult = new DisplayOffSendResult(DisplayOffSendStatus.Failed, 5),
        };

        var result = DisplayOffRequest.Send(native);

        Assert.Equal(DisplayOffResultKind.Failed, result.Kind);
        Assert.Contains("Win32 error 5", result.Message);
        Assert.Contains("0x00000005", result.Message);
    }

    [Fact]
    public void Success_sends_exactly_one_request_and_reports_requested()
    {
        var native = new FakeNative();

        var result = DisplayOffRequest.Send(native);

        Assert.Equal(DisplayOffResultKind.Success, result.Kind);
        Assert.Equal("Display-off requested", result.Message);
        Assert.Equal(1, native.SendCallCount);
        Assert.Equal(native.ShellWindow, native.LastSendWindow);
    }
}

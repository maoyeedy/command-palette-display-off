using System;
using System.Runtime.InteropServices;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.WindowsAndMessaging;

namespace DisplayOffExtension;

/// <summary>
/// Real native I/O over CsWin32-generated P/Invoke. Sends exactly one
/// WM_SYSCOMMAND / SC_MONITORPOWER (lParam 2 = power off) with SendMessageTimeoutW
/// and SMTO_ABORTIFHUNG. No SetThreadExecutionState, no power requests, no sleep.
/// </summary>
internal sealed class DisplayPowerNative : IDisplayPowerNative
{
    // Generous upper bound for the shell to answer; SMTO_ABORTIFHUNG also aborts
    // when the shell window's thread is hung.
    private const uint SendTimeoutMs = 2000;

    // ERROR_TIMEOUT: per the SendMessageTimeout docs, a zero return with this
    // error (or with error 0) means the call timed out.
    private const int ErrorTimeout = 1460;

    public IntPtr FindShellWindow()
    {
        return PInvoke.FindWindow("Progman", "Program Manager");
    }

    public IntPtr GetForegroundWindow()
    {
        return PInvoke.GetForegroundWindow();
    }

    public bool IsWindowVisible(IntPtr hwnd)
    {
        return PInvoke.IsWindowVisible((HWND)hwnd);
    }

    public unsafe DisplayOffSendResult SendMonitorPowerOff(IntPtr shellWindow)
    {
        nint result = PInvoke.SendMessageTimeout(
            (HWND)shellWindow,
            PInvoke.WM_SYSCOMMAND,
            (WPARAM)PInvoke.SC_MONITORPOWER,
            (LPARAM)2,
            SEND_MESSAGE_TIMEOUT_FLAGS.SMTO_ABORTIFHUNG,
            SendTimeoutMs,
            out _
        );

        if (result != 0)
        {
            return new DisplayOffSendResult(DisplayOffSendStatus.Sent, 0);
        }

        var error = Marshal.GetLastPInvokeError();
        // A zero return with error 0 or ERROR_TIMEOUT is a timeout/no response,
        // never a failure "caused by error 0"; anything else is a real Win32 error.
        return error == 0 || error == ErrorTimeout
            ? new DisplayOffSendResult(DisplayOffSendStatus.NoResponse, 0)
            : new DisplayOffSendResult(DisplayOffSendStatus.Failed, error);
    }
}

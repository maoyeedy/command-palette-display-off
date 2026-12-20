using System;

namespace DisplayOffExtension;

/// <summary>
/// Native I/O for the display-off request. Every member is mocked in tests;
/// the real implementation is <see cref="DisplayPowerNative"/>.
/// </summary>
internal interface IDisplayPowerNative
{
    /// <summary>FindWindowW("Progman", "Program Manager"); IntPtr.Zero when missing.</summary>
    IntPtr FindShellWindow();

    /// <summary>The current foreground window; IntPtr.Zero when there is none.</summary>
    IntPtr GetForegroundWindow();

    bool IsWindowVisible(IntPtr hwnd);

    /// <summary>
    /// SendMessageTimeoutW(WM_SYSCOMMAND, SC_MONITORPOWER, lParam 2, SMTO_ABORTIFHUNG).
    /// A zero return with Win32 error 0 or ERROR_TIMEOUT means timeout/no response;
    /// any other nonzero error is reported as-is. Error 0 is never presented as a
    /// failure cause.
    /// </summary>
    DisplayOffSendResult SendMonitorPowerOff(IntPtr shellWindow);
}

internal enum DisplayOffSendStatus
{
    Sent,
    NoResponse,
    Failed,
}

internal readonly record struct DisplayOffSendResult(DisplayOffSendStatus Status, int Win32Error);

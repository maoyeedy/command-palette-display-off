using System;

namespace DisplayOffExtension;

/// <summary>
/// The outcome of one display-off request, with user-facing wording that states
/// what actually happened. Success wording is the contract "Display-off requested";
/// it claims a request was sent, never a verified hardware state.
/// </summary>
internal enum DisplayOffResultKind
{
    Success,
    ShellNotFound,
    NoResponse,
    Failed,
}

internal readonly record struct DisplayOffResult(DisplayOffResultKind Kind, string Message);

/// <summary>
/// Finds the shell window and sends exactly one WM_SYSCOMMAND / SC_MONITORPOWER
/// request. Pure logic over <see cref="IDisplayPowerNative"/> so tests can mock
/// all native I/O.
/// </summary>
internal static class DisplayOffRequest
{
    public static DisplayOffResult Send(IDisplayPowerNative native)
    {
        var shell = native.FindShellWindow();
        if (shell == IntPtr.Zero)
        {
            return new DisplayOffResult(
                DisplayOffResultKind.ShellNotFound,
                "Could not find the Windows shell window (Progman); display-off was not requested."
            );
        }

        var send = native.SendMonitorPowerOff(shell);
        return send.Status switch
        {
            DisplayOffSendStatus.Sent => new DisplayOffResult(
                DisplayOffResultKind.Success,
                "Display-off requested"
            ),
            DisplayOffSendStatus.NoResponse => new DisplayOffResult(
                DisplayOffResultKind.NoResponse,
                "The shell did not respond to the display-off request (timed out); displays were not turned off."
            ),
            _ => new DisplayOffResult(
                DisplayOffResultKind.Failed,
                $"The display-off request failed with Win32 error {send.Win32Error} (0x{send.Win32Error:X8}); displays were not turned off."
            ),
        };
    }
}

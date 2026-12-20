using System;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace DisplayOffExtension;

/// <summary>
/// The single top-level command. Invoke runs on a host background thread while the
/// palette stays open and responsive, so the starting delay happens inside this
/// invocation (never a fire-and-forget timer after returning: the host can tear the
/// extension down). Dismissing the palette (Escape) during the delay cancels the send.
/// </summary>
internal sealed partial class TurnOffDisplaysCommand : InvokableCommand
{
    private readonly IDisplayOffSettings _settings;
    private readonly IDisplayPowerNative _native;
    private readonly ISleeper _sleeper;

    public TurnOffDisplaysCommand(
        IDisplayOffSettings settings,
        IDisplayPowerNative native,
        ISleeper sleeper
    )
    {
        _settings = settings;
        _native = native;
        _sleeper = sleeper;

        Name = "Turn off displays";
        Icon = Resources.IconDisplayOff;
    }

    public override ICommandResult Invoke()
    {
        var status = new StatusMessage
        {
            Message = "Turning off displays...",
            State = MessageState.Info,
            Progress = new ProgressState { IsIndeterminate = true },
        };
        ExtensionHost.ShowStatus(status, StatusContext.Page);

        bool cancelled;
        try
        {
            // The palette window is the foreground window when the command is activated
            // from the palette. If it hides before the delay elapses (Escape, focus loss),
            // cancel before the send. A zero handle means we cannot tell; send anyway.
            var palette = _native.GetForegroundWindow();
            cancelled = CancellableDelay.Wait(
                TimeSpan.FromMilliseconds(_settings.DelayMs),
                () => palette != IntPtr.Zero && !_native.IsWindowVisible(palette),
                _sleeper
            );
        }
        finally
        {
            ExtensionHost.HideStatus(status);
        }

        if (cancelled)
        {
            // The palette was dismissed while waiting; nothing was sent.
            return CommandResult.KeepOpen();
        }

        var result = DisplayOffRequest.Send(_native);
        return CommandResult.ShowToast(result.Message);
    }
}

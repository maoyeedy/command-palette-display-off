using System;

namespace DisplayOffExtension;

/// <summary>
/// Waits out the starting delay in small slices so a cancellation that arrives
/// mid-delay (the palette being dismissed) still prevents the send. Returns true
/// when cancelled. The delay itself is parsed and clamped by <see cref="DelaySettings"/>.
/// </summary>
internal static class CancellableDelay
{
    private static readonly TimeSpan Slice = TimeSpan.FromMilliseconds(25);

    public static bool Wait(TimeSpan delay, Func<bool> isCancelled, ISleeper sleeper)
    {
        var remaining = delay;
        while (remaining > TimeSpan.Zero)
        {
            if (isCancelled())
            {
                return true;
            }

            var slice = remaining < Slice ? remaining : Slice;
            sleeper.Sleep(slice);
            remaining -= slice;
        }

        return isCancelled();
    }
}

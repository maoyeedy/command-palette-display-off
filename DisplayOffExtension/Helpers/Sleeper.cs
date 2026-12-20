using System;
using System.Threading;

namespace DisplayOffExtension;

/// <summary>Sleep abstraction so tests never wait on a real clock.</summary>
internal interface ISleeper
{
    void Sleep(TimeSpan duration);
}

internal sealed class SystemSleeper : ISleeper
{
    public void Sleep(TimeSpan duration)
    {
        Thread.Sleep(duration);
    }
}

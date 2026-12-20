using System;
using Xunit;

namespace DisplayOffExtension.Tests;

public sealed class CancellableDelayTests
{
    private sealed class FakeSleeper : ISleeper
    {
        public TimeSpan TotalSlept;

        public void Sleep(TimeSpan duration) => TotalSlept += duration;
    }

    [Fact]
    public void Cancelled_before_the_first_slice_sleeps_nothing()
    {
        var sleeper = new FakeSleeper();

        var cancelled = CancellableDelay.Wait(TimeSpan.FromMilliseconds(500), () => true, sleeper);

        Assert.True(cancelled);
        Assert.Equal(TimeSpan.Zero, sleeper.TotalSlept);
    }

    [Fact]
    public void Cancelled_mid_delay_stops_early()
    {
        var sleeper = new FakeSleeper();
        var checks = 0;

        var cancelled = CancellableDelay.Wait(
            TimeSpan.FromMilliseconds(500),
            () => ++checks >= 3,
            sleeper
        );

        Assert.True(cancelled);
        Assert.Equal(TimeSpan.FromMilliseconds(50), sleeper.TotalSlept);
    }

    [Fact]
    public void An_uncancelled_delay_sleeps_the_whole_duration()
    {
        var sleeper = new FakeSleeper();

        var cancelled = CancellableDelay.Wait(TimeSpan.FromMilliseconds(500), () => false, sleeper);

        Assert.False(cancelled);
        Assert.Equal(TimeSpan.FromMilliseconds(500), sleeper.TotalSlept);
    }

    [Fact]
    public void Zero_delay_still_checks_cancellation_once()
    {
        var sleeper = new FakeSleeper();

        Assert.True(CancellableDelay.Wait(TimeSpan.Zero, () => true, sleeper));
        Assert.False(CancellableDelay.Wait(TimeSpan.Zero, () => false, sleeper));
        Assert.Equal(TimeSpan.Zero, sleeper.TotalSlept);
    }

    [Fact]
    public void The_last_slice_is_shortened_to_the_remaining_time()
    {
        var sleeper = new FakeSleeper();

        var cancelled = CancellableDelay.Wait(TimeSpan.FromMilliseconds(30), () => false, sleeper);

        Assert.False(cancelled);
        Assert.Equal(TimeSpan.FromMilliseconds(30), sleeper.TotalSlept);
    }
}

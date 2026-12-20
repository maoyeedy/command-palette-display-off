using System;
using System.Globalization;

namespace DisplayOffExtension;

/// <summary>
/// Parses the raw delay setting and clamps it to 0-5000 ms. Empty or unparseable
/// values fall back to the 500 ms default; numeric values outside the range clamp
/// to the nearest bound.
/// </summary>
internal static class DelaySettings
{
    public const int DefaultMs = 500;
    public const int MinMs = 0;
    public const int MaxMs = 5000;

    public static int ParseDelayMs(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return DefaultMs;
        }

        if (
            !int.TryParse(
                raw.Trim(),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var ms
            )
        )
        {
            return DefaultMs;
        }

        return Math.Clamp(ms, MinMs, MaxMs);
    }
}

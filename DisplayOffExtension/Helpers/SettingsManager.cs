using System.IO;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace DisplayOffExtension;

/// <summary>Reads the delay setting; the only persisted state of this extension.</summary>
internal interface IDisplayOffSettings
{
    int DelayMs { get; }
}

internal sealed class SettingsManager : JsonSettingsManager, IDisplayOffSettings
{
    private readonly TextSetting _delayMsSetting;

    public int DelayMs => DelaySettings.ParseDelayMs(_delayMsSetting.Value);

    private static string SettingsJsonPath()
    {
        var directory = Utilities.BaseSettingsPath("DisplayOffExtension");
        Directory.CreateDirectory(directory);
        return Path.Combine(directory, "settings.json");
    }

    public SettingsManager()
    {
        FilePath = SettingsJsonPath();

        _delayMsSetting = new TextSetting(
            key: "delayMs",
            label: "Delay before the request (ms)",
            description: "Wait after activation so the activating keystroke finishes. Clamped to 0-5000; default 500. Dismissing the palette cancels the request.",
            defaultValue: "500"
        );

        Settings.Add(_delayMsSetting);

        LoadSettings();

        Settings.SettingsChanged += (sender, args) =>
        {
            SaveSettings();
        };
    }
}

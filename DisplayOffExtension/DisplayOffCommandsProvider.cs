using System;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace DisplayOffExtension;

public partial class DisplayOffCommandsProvider : CommandProvider
{
    private readonly ICommandItem[] _commands;
    private readonly SettingsManager _settingsManager = new();

    public DisplayOffCommandsProvider()
    {
        DisplayName = "Display Off";
        Icon = Resources.IconDisplayOff;

        Settings = new ExtensionSettings(_settingsManager);

        var command = new TurnOffDisplaysCommand(
            _settingsManager,
            new DisplayPowerNative(),
            new SystemSleeper()
        );
        _commands =
        [
            new CommandItem(command)
            {
                Title = command.Name,
                Subtitle = "Turn off all displays. Windows and apps keep running.",
            },
        ];
    }

    public override ICommandItem[] TopLevelCommands()
    {
        return _commands;
    }

    public override void Dispose()
    {
        base.Dispose();
        GC.SuppressFinalize(this);
    }
}

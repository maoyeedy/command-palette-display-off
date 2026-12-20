using Microsoft.CommandPalette.Extensions.Toolkit;

namespace DisplayOffExtension;

public static class Resources
{
    // The repo's own monitor mark (root icon.svg, scripts/Generate-Assets.py);
    // used for the provider and the command. Never Microsoft logo artwork.
    public static IconInfo IconDisplayOff => IconHelpers.FromRelativePath("Assets\\AppIcon.png");
}

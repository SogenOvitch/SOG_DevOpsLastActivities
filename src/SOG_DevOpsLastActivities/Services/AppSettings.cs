using WpfKit.Settings;
using WpfKit.Windows;

namespace SOG_DevOpsLastActivities.Services;

/// <summary>
/// User preferences kept between sessions in %APPDATA%\SOG_DevOpsLastActivities\settings.json, through WpfKit: a
/// corrupt or unreadable file gives the defaults, a failed save is ignored. A new preference is a new property.
/// The configurations are not here: each is its own file in the Configs folder beside it (<see cref="ConfigStore"/>).
/// </summary>
public sealed class AppSettings
{
    /// <summary>The main window's size and position; null until the tool was closed once.</summary>
    public WindowPlacement? Window { get; set; }

    public static JsonSettingsStore<AppSettings> Open() => JsonSettingsStore<AppSettings>.ForApp("SOG_DevOpsLastActivities");
}

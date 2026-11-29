using XboxControllerStation.Core.Localization;

namespace XboxControllerStation.Core.Settings;

public sealed record AppSettings(
    int CursorSensitivity = AppSettings.DefaultCursorSensitivity,
    int DeadZonePercent = AppSettings.DefaultDeadZonePercent,
    int ScrollSpeed = AppSettings.DefaultScrollSpeed,
    Language Language = Language.English)
{
    public const int MinCursorSensitivity = 1;
    public const int MaxCursorSensitivity = 10;
    public const int DefaultCursorSensitivity = 5;

    public const int MinDeadZonePercent = 0;
    public const int MaxDeadZonePercent = 50;
    public const int DefaultDeadZonePercent = 24;

    public const int MinScrollSpeed = 1;
    public const int MaxScrollSpeed = 10;
    public const int DefaultScrollSpeed = 5;

    public static AppSettings Default { get; } = new();

    public AppSettings Normalize() => new(
        InRangeOrDefault(CursorSensitivity, MinCursorSensitivity, MaxCursorSensitivity, DefaultCursorSensitivity),
        InRangeOrDefault(DeadZonePercent, MinDeadZonePercent, MaxDeadZonePercent, DefaultDeadZonePercent),
        InRangeOrDefault(ScrollSpeed, MinScrollSpeed, MaxScrollSpeed, DefaultScrollSpeed),
        Enum.IsDefined(Language) ? Language : Default.Language);

    private static int InRangeOrDefault(int value, int min, int max, int fallback) =>
        value >= min && value <= max ? value : fallback;
}

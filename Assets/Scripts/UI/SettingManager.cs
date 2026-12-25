using System.Collections.Generic;

public sealed class SettingManager
{
    public const float DefaultMouseSensitivity = 0.5f;
    public float MouseSensitivity { get; set; } = DefaultMouseSensitivity;
    public string Language { get; set; } = "en";
    public string Resolution { get; set; } = "1920x1080";
    public int FrameRate { get; set; } = 60;
    public float SoundVolumeMaster { get; set; } = 0.5f;
    public float SoundVolumeSfx { get; set; } = 0.5f;
    public float SoundVolumeMusic { get; set; } = 0.5f;
    public float SoundVolumePlayers { get; set; } = 0.5f;

    private static readonly Dictionary<string, string> LangCodeMap = new()
    {
        { "Russian", "ru" },
        { "English", "en" },
        { "German", "de" },
    };

    private static Dictionary<string, (int Width, int Height)> ResolutionCodeMap = new()
    {
        { "1280x720", (1280, 720) },
        { "1920x1080", (1920, 1080) },
        { "2560x1440", (2560, 1440) },
        { "3840x2160", (3840, 2160) },
    };

    public (int Width, int Height) ResolutionCode => ResolutionCodeMap.GetValueOrDefault(Resolution, (1920, 1080));
    public string LanguageCode => LangCodeMap.GetValueOrDefault(Language, Language);
}

using System.Collections.Generic;

public sealed class SettingManager
{
    public const float DefaultMouseSensitivity = 0.5f;
    public float MouseSensitivity { get; set; } = DefaultMouseSensitivity;
    public string Language { get; set; } = "en";

    private static readonly Dictionary<string, string> LangCodeMap = new()
    {
        { "Russian", "ru" },
        { "English", "en" },
        { "German",  "de" },
    };

    public string LanguageCode => LangCodeMap.GetValueOrDefault(Language, Language);
    public float SoundVolume { get; set; } = 25f;
}
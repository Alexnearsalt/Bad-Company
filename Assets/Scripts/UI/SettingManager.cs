using System;
using System.Collections.Generic;
using UnityEngine;

public static class SettingManager
{
    public static float MouseSensitivity { get; set; } = 0.1f;
    public static string Language { get; set; } = "en";
    
    private static readonly Dictionary<string, string> LangCodeMap = new()
    {
        { "Russian", "ru" },
        { "English", "en" },
        { "German",  "de" },
    };

    public static string ReturnLanguage(string language)
    {
        return LangCodeMap.TryGetValue(language, out var result) ? result : language;
    }
    
}
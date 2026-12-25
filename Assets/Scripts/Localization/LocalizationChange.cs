using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;
using Zenject;

public class LocalizationChange : MonoBehaviour
{
    [Inject] private SettingManager settings;
    [SerializeField] private UISettings uiSettings;

    private IEnumerator Start()
    {
        yield return LocalizationSettings.SelectedLocaleAsync;
        settings.Language = LocalizationSettings.SelectedLocale.Identifier.Code;
        uiSettings.SelectLanguage(settings.LanguageCode == "ru" ? 0 : 1);
    }

    private void OnEnable()
    {
        uiSettings.OnChangingSettings += ChangeLanguage;
    }

    private void OnDisable()
    {
        uiSettings.OnChangingSettings -= ChangeLanguage;
    }

    private void ChangeLanguage()
    {
        if (LocalizationSettings.SelectedLocale.Identifier.Code == settings.LanguageCode)
            return;

        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(settings.LanguageCode);
    }
}

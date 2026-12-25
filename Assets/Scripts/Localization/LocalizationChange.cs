using UnityEngine;
using UnityEngine.Localization.Settings;

public class LocalizationChange : MonoBehaviour
{
    [Zenject.Inject] private SettingManager settings;
    [SerializeField] private UISettings uiSettings;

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
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(settings.LanguageCode);
    }
}

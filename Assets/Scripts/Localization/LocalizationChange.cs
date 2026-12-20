using UnityEngine;
using UnityEngine.Localization.Settings;

public class LocalizationChange : MonoBehaviour
{
    [Zenject.Inject] private SettingManager settings;
    [SerializeField] private UISettings uiSettings;

    private void OnEnable()
    {
        uiSettings.ChangingSettings += ChangeLanguage;
    }

    private void OnDisable()
    {
        uiSettings.ChangingSettings -= ChangeLanguage;
    }

    private void ChangeLanguage()
    {
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(settings.LanguageCode);
    }
}

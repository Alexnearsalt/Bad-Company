using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.Localization.Settings;

public class LocalizationChange : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdown;
    [SerializeField] private UISettings  uiSettings;
    private Coroutine SetLanguages;

    private void OnEnable()
    {
        uiSettings.ChangingSettings +=  ChangeLanguage;
    }

    private void OnDisable()
    {
        uiSettings.ChangingSettings -=  ChangeLanguage;
    }

    private void ChangeLanguage()
    {
        SetLanguages = StartCoroutine(SetLanguage());
    }
    
    private IEnumerator SetLanguage()
    {
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(SettingManager.ReturnLanguage(SettingManager.Language));
        //LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[SettingManager.Language];
        yield return LocalizationSettings.InitializationOperation;
    }
}
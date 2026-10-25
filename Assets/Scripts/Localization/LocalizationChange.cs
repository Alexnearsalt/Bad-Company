using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.Localization.Settings;

public class LocalizationChange : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdown;
    public string Language { get; private set; }
    private Coroutine SetLanguages;


    
    public void ChangeLanguage()
    {
        SetLanguages = StartCoroutine(SetLanguage(dropdown.value));
        Language = LocalizationSettings.SelectedLocale.Identifier.Code;
        Debug.Log(Language);
    }

    private IEnumerator SetLanguage(int localId)
    {
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[localId];
        yield return LocalizationSettings.InitializationOperation;
    }
}

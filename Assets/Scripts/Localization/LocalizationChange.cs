using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.Localization.Settings;

public class LocalizationChange : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdown;
    public int Language { get; private set; }
    private Coroutine SetLanguages;

    private void Awake()
    {
        Language = 0;
    }
    
    public void ChangeLanguage()
    {
        Language = dropdown.value;
        SetLanguages = StartCoroutine(SetLanguage(Language));
        
    }

    private IEnumerator SetLanguage(int localId)
    {
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[localId];
        yield return LocalizationSettings.InitializationOperation;
    }
}

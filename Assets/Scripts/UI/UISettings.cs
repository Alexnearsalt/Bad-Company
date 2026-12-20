using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISettings : MonoBehaviour
{
    [Zenject.Inject] private SettingManager settings;
    [SerializeField] private Slider MouseSens;
    [SerializeField] private TMP_Dropdown LocalizationLanguge;
    public event Action ChangingSettings;
    
    public void SaveSettings()
    {
        settings.Language = LocalizationLanguge.options[LocalizationLanguge.value].text;
        settings.MouseSensitivity = MouseSens.value;
        ChangingSettings?.Invoke();
    }
}

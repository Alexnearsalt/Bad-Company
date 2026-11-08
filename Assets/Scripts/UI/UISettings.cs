using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISettings : MonoBehaviour
{
    [SerializeField] private Slider MouseSens;
    [SerializeField] private TMP_Dropdown LocalizationLanguge;
    public event Action ChangingSettings;
    
    public void SaveSettings()
    {
        try
        {
            var index = LocalizationLanguge.value;

            var selectedText = LocalizationLanguge.options[index].text;
            
            SettingManager.Language = selectedText;

            SettingManager.MouseSensitivity = MouseSens.value;
            ChangingSettings?.Invoke();
        }
        catch (Exception e)
        {
            Debug.Log(e);
            throw;
        }
    }
}
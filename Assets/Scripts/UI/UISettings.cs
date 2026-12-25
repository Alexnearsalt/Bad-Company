using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISettings : MonoBehaviour
{
    [Zenject.Inject] private SettingManager settings;
    [SerializeField] private Slider MouseSens;
    [SerializeField] private TMP_Dropdown LocalizationLanguge;
    //[SerializeField] private Slider SoundVolume;
    public event Action OnChangingSettings;

    public void SaveSettings()
    {
        try
        {
            settings.Language = LocalizationLanguge.options[LocalizationLanguge.value].text;
            settings.MouseSensitivity = MouseSens.value;
           // settings.SoundVolume = SoundVolume.value;
            OnChangingSettings?.Invoke();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
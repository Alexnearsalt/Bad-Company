using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISettings : MonoBehaviour
{
    [Zenject.Inject] private SettingManager settings;
    [SerializeField] private Slider MouseSens;
    [SerializeField] private TMP_Dropdown LocalizationLanguge;
    //[SerializeField] private TMP_Dropdown Resolution;
    // [SerializeField] private Slider SoundVolumeMaster;
    // [SerializeField] private Slider SoundVolumeMusic;
    // [SerializeField] private Slider SoundVolumeSFX;
    public event Action OnChangingSettings;

    public void SaveSettings()
    {
        try
        {
            settings.Language = LocalizationLanguge.options[LocalizationLanguge.value].text;
            settings.MouseSensitivity = MouseSens.value;
            // settings.SoundVolumeMaster = SoundVolumeMaster.value;
            // settings.SoundVolumeMusic = SoundVolumeMusic.value;
            // settings.SoundVolumeSFX = SoundVolumeSFX.value;
            //settings.Resolution = Resolution.options[Resolution.value].text;
            OnChangingSettings?.Invoke();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
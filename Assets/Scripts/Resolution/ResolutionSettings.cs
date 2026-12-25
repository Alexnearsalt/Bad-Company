using UnityEngine;

public class ResolutionSettings : MonoBehaviour
{
    [Zenject.Inject] private SettingManager settings;
    [SerializeField] private UISettings uiSettings;

    private void OnEnable()
    {
        uiSettings.OnChangingSettings += UiOnChangingSettings;
    }
    
    private void OnDisable()
    {
        uiSettings.OnChangingSettings -= UiOnChangingSettings;
    }

    private void UiOnChangingSettings()
    {
        var (width, hight) = settings.ResolutionCode;
        Screen.SetResolution(width, hight, Screen.fullScreen);
    }
}
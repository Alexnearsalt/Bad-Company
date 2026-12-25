using UnityEngine;
using Zenject;

public class ResolutionSettings : MonoBehaviour
{
    [Inject] private SettingManager settings;
    [SerializeField] private UISettings uiSettings;
    private string appliedResolution;

    private void Awake()
    {
        appliedResolution = $"{Screen.width}x{Screen.height}";
        settings.Resolution = appliedResolution;
    }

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
        if (settings.Resolution == appliedResolution)
            return;
        var (width, height) = settings.ResolutionCode;
        Screen.SetResolution(width, height, Screen.fullScreenMode);
        appliedResolution = settings.Resolution;
    }
}

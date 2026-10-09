using System.Collections.Generic;
using UnityEngine;

public class SwitchPanel : MonoBehaviour
{
    [Header("Панели меню")] [SerializeField]
    private GameObject mainMenuPanel;

    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject settingsPanelVideo;
    [SerializeField] private GameObject settingsPanelAudio;
    [SerializeField] private GameObject settingsPanelControl;
    [SerializeField] private GameObject settingsPanelInterface;

    public void OpenMainMenu()
    {
        settingsPanel.SetActive(false);

        mainMenuPanel.SetActive(true);
    }

    public void OpenSettingsMenu()
    {
        mainMenuPanel.SetActive(false);

        settingsPanel.SetActive(true);
    }

    public void OpenSettingsVideo()
    {
        mainMenuPanel.SetActive(false);
        settingsPanelAudio.SetActive(false);
        settingsPanelControl.SetActive(false);
        settingsPanelInterface.SetActive(false);

        settingsPanelVideo.SetActive(true);
    }

    public void OpenSettingsAudio()
    {
        mainMenuPanel.SetActive(false);
        settingsPanelVideo.SetActive(false);
        settingsPanelControl.SetActive(false);
        settingsPanelInterface.SetActive(false);

        settingsPanelAudio.SetActive(true);
    }

    public void OpenSettingsControl()
    {
        mainMenuPanel.SetActive(false);
        settingsPanelVideo.SetActive(false);
        settingsPanelAudio.SetActive(false);
        settingsPanelInterface.SetActive(false);

        settingsPanelControl.SetActive(true);
    }

    public void OpenSettingsInterface()
    {
        mainMenuPanel.SetActive(false);
        settingsPanelVideo.SetActive(false);
        settingsPanelAudio.SetActive(false);
        settingsPanelControl.SetActive(true);

        settingsPanelInterface.SetActive(true);
    }
}
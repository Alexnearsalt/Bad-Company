using Zenject;
using UnityEngine;

public class SwitchPanel : MonoBehaviour
{
    [Header("Панели меню")] [SerializeField]
    private GameObject mainCanvas;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject connectionPanel;
    [SerializeField] private GameObject settingsPanelVideo;
    [SerializeField] private GameObject settingsPanelAudio;
    [SerializeField] private GameObject settingsPanelControl;
    [SerializeField] private GameObject settingsPanelInterface;

    [Inject] private SteamLobbyManager lobbyManager;

    private void OnEnable() => lobbyManager.LobbyEntered += OnLobbyEntered;
    private void OnDisable()
    {
    if (lobbyManager != null)
        lobbyManager.LobbyEntered -= OnLobbyEntered;
    }

    public void OnLobbyEntered(Steamworks.Data.Lobby lobby)
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        connectionPanel.SetActive(true);
    }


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

    public void OpenConnectionMenu()
    {
        mainMenuPanel.SetActive(false);
        connectionPanel.SetActive(true);
    }

    public void CloseConnectionMenu()
    {
        connectionPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void OpenSettingsVideo() => ShowSettingsTab(settingsPanelVideo);
    public void OpenSettingsAudio() => ShowSettingsTab(settingsPanelAudio);
    public void OpenSettingsControl() => ShowSettingsTab(settingsPanelControl);
    public void OpenSettingsInterface() => ShowSettingsTab(settingsPanelInterface);

    private void ShowSettingsTab(GameObject tab)
    {
        mainMenuPanel.SetActive(false);
        settingsPanelVideo.SetActive(tab == settingsPanelVideo);
        settingsPanelAudio.SetActive(tab == settingsPanelAudio);
        settingsPanelControl.SetActive(tab == settingsPanelControl);
        settingsPanelInterface.SetActive(tab == settingsPanelInterface);
    }
}
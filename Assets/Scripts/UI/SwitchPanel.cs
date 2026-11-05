using UnityEngine;

public class SwitchPanel : MonoBehaviour
{
    [Header("Панели меню")] [SerializeField]
    private GameObject mainCanvas;

    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject connectionPanel;


    [Header("Панели меню")] [SerializeField]
    private GameObject menuCanvas;

    [SerializeField] private GameObject settingsMenuCanvas;
    [SerializeField] private GameObject connectionMenuCanvas;

    [Header("Вкладки меню")] [SerializeField]
    private GameObject settingsPanelVideo;

    [SerializeField] private GameObject settingsPanelAudio;
    [SerializeField] private GameObject settingsPanelControl;
    [SerializeField] private GameObject settingsPanelInterface;


    [SerializeField] private SteamLobbyManager lobbyManager;

    private void OnEnable() => lobbyManager.LobbyEntered += OnLobbyEntered;

    private void OnDisable()
    {
        if (lobbyManager != null)
            lobbyManager.LobbyEntered -= OnLobbyEntered;
    }

    public void OnLobbyEntered(Steamworks.Data.Lobby lobby)
    {
        //mainMenuPanel.SetActive(false);
        //settingsPanel.SetActive(false);
        // connectionPanel.SetActive(true);

        //connectionMenuCanvas.SetActive(false);
        //settingsMenuCanvas.SetActive(false);
        //MenuCanvas.SetActive(true);
    }

    public void CloseMenu() => CloseMenu(menuCanvas);
    public void OpenMainMenu() => ShowOnly(menuCanvas);
    public void OpenSettingsMenu() => ShowOnly(settingsMenuCanvas);
    public void OpenConnectionMenu() => ShowOnly(connectionMenuCanvas);

    public void OpenSettingsVideo() => ShowSettingsTab(settingsPanelVideo);
    public void OpenSettingsAudio() => ShowSettingsTab(settingsPanelAudio);
    public void OpenSettingsControl() => ShowSettingsTab(settingsPanelControl);
    public void OpenSettingsInterface() => ShowSettingsTab(settingsPanelInterface);

    private void ShowSettingsTab(GameObject obj)
    {
        settingsPanelVideo.SetActive(obj == settingsPanelVideo);
        settingsPanelAudio.SetActive(obj == settingsPanelAudio);
        settingsPanelControl.SetActive(obj == settingsPanelControl);
        settingsPanelInterface.SetActive(obj == settingsPanelInterface);
    }

    private void ShowOnly(GameObject obj)
    {
        menuCanvas.SetActive(obj == menuCanvas);
        settingsMenuCanvas.SetActive(obj == settingsMenuCanvas);
        connectionMenuCanvas.SetActive(obj == connectionMenuCanvas);
    }

    private void CloseMenu(GameObject obj)
    {
        menuCanvas.SetActive(false);
        settingsMenuCanvas.SetActive(false);
        connectionMenuCanvas.SetActive(false);
    }
}
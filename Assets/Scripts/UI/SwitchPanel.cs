using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;

public class SwitchPanel : MonoBehaviour
{
    [FormerlySerializedAs("menuCanvas")] [Header("Панели меню")] [SerializeField]
    private GameObject Menu;

    [FormerlySerializedAs("settingsMenuCanvas")] [SerializeField]
    private GameObject Settings;

    [FormerlySerializedAs("connectionMenuCanvas")] [SerializeField]
    private GameObject Connection;

    [Header("Вкладки меню")] [SerializeField]
    private GameObject settingsPanelVideo;

    [SerializeField] private GameObject settingsPanelAudio;
    [SerializeField] private GameObject settingsPanelControl;
    [SerializeField] private GameObject settingsPanelInterface;
    
    [Header("Скрипты")]
    [SerializeField] private Cursor cursor;
    private static SteamLobbyManager lobbyManager => SteamLobbyManager.Instance;

    private void OnEnable()
    {
        lobbyManager.LobbyEntered += OnLobbyEntered;
        UnitySceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        lobbyManager.LobbyEntered -= OnLobbyEntered;
        UnitySceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode sceneMode)
    {
        if (scene.name != SceneLoader.Instance.MenuScene)
        {
            CloseMenu();
            cursor.HideCursor();
        }
    }

    public void OnLobbyEntered(Steamworks.Data.Lobby lobby)
    {
        OpenConnectionMenu();
    }
    
    public void CloseMenu() => CloseMenu(Menu);
    public void OpenMainMenu() => ShowOnly(Menu);
    public void OpenSettingsMenu() => ShowOnly(Settings);
    public void OpenConnectionMenu() => ShowOnly(Connection);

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
        if (Menu != null) Menu.SetActive(obj == Menu);
        if (Settings != null) Settings.SetActive(obj == Settings);
        if (Connection != null) Connection.SetActive(obj == Connection);
        Debug.Log(obj);
    }

    private void CloseMenu(GameObject obj)
    {
        if (Menu != null) Menu.SetActive(false);
        if (Settings != null)Settings.SetActive(false);
        if (Connection != null)Connection.SetActive(false);
    }
}
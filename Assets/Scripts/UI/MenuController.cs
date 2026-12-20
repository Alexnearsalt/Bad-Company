using Steamworks.Data;
using UnityEngine;
using Zenject;

public class MenuController : MonoBehaviour
{
    private const int MainScreen = 0;
    private const int LobbyScreen = 1;

    [SerializeField] private SwitchPanel panel;
    [Inject] private SteamLobbyManager lobby;
    [Inject] private PauseMenu settings;
    private int returnScreen = MainScreen;

    private void OnEnable()
    {
        lobby.LobbyEntered += OnLobbyEntered;
        lobby.LeftLobby += OnLobbyLeft;
        settings.Closed += OnSettingsClosed;
    }

    private void OnDisable()
    {
        lobby.LobbyEntered -= OnLobbyEntered;
        lobby.LeftLobby -= OnLobbyLeft;
        settings.Closed -= OnSettingsClosed;
    }

    private void OnLobbyEntered(Lobby _)
    {
        settings.Hide();
        panel.OpenPanel(LobbyScreen);
    }

    private void OnLobbyLeft()
    {
        returnScreen = MainScreen;
        if (!settings.IsOpen)
            panel.OpenPanel(MainScreen);
    }

    private void OnSettingsClosed() => panel.OpenPanel(returnScreen);

    public void OpenSettings()
    {
        if (!panel.IsOpen)
            return;

        returnScreen = panel.CurrentIndex;
        panel.HideAll();
        settings.Show();
    }
}

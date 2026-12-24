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

    private void Start() => SyncScreen();

    private void OnEnable()
    {
        lobby.LobbyEntered += OnLobbyEntered;
        lobby.LeftLobby += SyncScreen;
        settings.Closed += SyncScreen;

        if (didStart)
            SyncScreen();
    }

    private void OnDisable()
    {
        lobby.LobbyEntered -= OnLobbyEntered;
        lobby.LeftLobby -= SyncScreen;
        settings.Closed -= SyncScreen;
    }

    private void OnLobbyEntered(Lobby _)
    {
        if (settings.IsOpen)
            settings.Hide();
        SyncScreen();
    }

    private void SyncScreen()
    {
        if (settings.IsOpen)
            return;

        var screen = lobby.CurrentLobby.HasValue ? LobbyScreen : MainScreen;
        if (panel.CurrentIndex != screen)
            panel.OpenPanel(screen);
    }

    public void OpenSettings()
    {
        if (!panel.IsOpen)
            return;

        panel.HideAll();
        settings.Show();
    }
}

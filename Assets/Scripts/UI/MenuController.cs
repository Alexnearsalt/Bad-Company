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

    private void OnEnable()
    {
        lobby.LobbyEntered += OnLobbyEntered;
        lobby.LeftLobby += ShowMainMenu;
        settings.Closed += ShowMainMenu;
    }

    private void OnDisable()
    {
        lobby.LobbyEntered -= OnLobbyEntered;
        lobby.LeftLobby -= ShowMainMenu;
        settings.Closed -= ShowMainMenu;
    }

    private void OnLobbyEntered(Lobby _)
    {
        settings.Hide();
        panel.OpenPanel(LobbyScreen);
    }

    private void ShowMainMenu() => panel.OpenPanel(MainScreen);

    public void OpenSettings()
    {
        panel.HideAll();
        settings.Show();
    }
}

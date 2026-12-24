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
    [Inject] private WindowNavigation<WindowType> navigation;

    private void OnEnable()
    {
        lobby.LobbyEntered += OnLobbyEntered;
        lobby.LeftLobby += OnLobbyLeft;
        navigation.WindowChanged += Display;
    }

    private void OnDisable()
    {
        lobby.LobbyEntered -= OnLobbyEntered;
        lobby.LeftLobby -= OnLobbyLeft;
        navigation.WindowChanged -= Display;
    }

    private void OnLobbyEntered(Lobby _)
    {
        navigation.Reset(WindowType.Lobby);
    }

    private void OnLobbyLeft()
    {
        if (settings.IsOpen)
            navigation.SetReturnWindow(WindowType.MainMenu);
        else
            navigation.Reset(WindowType.MainMenu);
    }

    private void Display(WindowType window)
    {
        switch (window)
        {
            case WindowType.MainMenu:
                panel.OpenPanel(MainScreen);
                break;
            case WindowType.Lobby:
                panel.OpenPanel(LobbyScreen);
                break;
            default:
                panel.HideAll();
                break;
        }
    }

    public void OpenSettings()
    {
        if (!panel.IsOpen)
            return;

        var from = panel.CurrentIndex == LobbyScreen ? WindowType.Lobby : WindowType.MainMenu;
        navigation.Open(from, WindowType.Settings);
    }
}

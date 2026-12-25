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

    private void Start() => SyncScreen();

    private void OnEnable()
    {
        lobby.LobbyEntered += OnLobbyEntered;
        lobby.LeftLobby += OnLobbyLeft;
        navigation.WindowChanged += Display;
        if (didStart)
            SyncScreen();
    }

    private void OnDisable()
    {
        lobby.LobbyEntered -= OnLobbyEntered;
        lobby.LeftLobby -= OnLobbyLeft;
        navigation.WindowChanged -= Display;
    }

    private void OnLobbyEntered(Lobby _)
    {
        if (settings.IsOpen)
            settings.Hide();
        navigation.Reset(WindowType.Lobby);
    }

    private void OnLobbyLeft()
    {
        if (settings.IsOpen)
            navigation.SetReturnWindow(WindowType.MainMenu);
        else
            navigation.Reset(WindowType.MainMenu);
    }

    private void SyncScreen()
    {
        var window = lobby.CurrentLobby.HasValue ? WindowType.Lobby : WindowType.MainMenu;
        if (settings.IsOpen)
            navigation.SetReturnWindow(window);
        else
            navigation.Reset(window);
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
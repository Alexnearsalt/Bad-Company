using System;
using UnityEngine;

public class MenuController : MonoBehaviour
{
    [SerializeField] private SwitchPanel panel;
    [SerializeField] private Cursor cursor;
    [SerializeField] private LobbyActions  lobby;

    private bool IsOpenMenu, IsSceneLoaded;
    private GameInput _gameInput;
    private CharacterController _controller;

    private void Awake()
    {
        _controller = new CharacterController();
        _gameInput = new GameInput(_controller);
    }
    
    private void OnEnable()
    {
        _controller.Enable();
        _gameInput.OpenMenuUi += OnOpenMenu;
        lobby.SwitchScenes += LobbyOnSceneLoaded;
    }

    private void OnDisable()
    {
        _controller.Disable();
        _gameInput.OpenMenuUi -= OnOpenMenu;
        lobby.SwitchScenes -= LobbyOnSceneLoaded;
    }

    private void OpenMenu()
    {
        panel.OpenSettingsMenu();
        cursor.ShowCursor();
    }

    private void CloseMenu()
    {
        panel.CloseMenu();
        cursor.HideCursor();
    }
    
    private void LobbyOnSceneLoaded(bool value)
    {
        IsSceneLoaded = value;
    }
    
    private void OnOpenMenu(bool value)
    {
        if (!IsSceneLoaded) return;
        if (!value) return;     
        if (!IsOpenMenu)
        {
            OpenMenu();
            IsOpenMenu = true;
        }
        else
        {
            CloseMenu();
            IsOpenMenu = false;
        }
    }
}
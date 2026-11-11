using System;
using UnityEngine;

public class MenuController : MonoBehaviour
{
    [SerializeField] private SwitchPanel panel;
    [SerializeField] private Cursor cursor;

    private bool IsOpenMenu;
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
    }

    private void OnDisable()
    {
        _controller.Disable();
        _gameInput.OpenMenuUi -= OnOpenMenu;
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

    private void OnOpenMenu(bool value)
    {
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
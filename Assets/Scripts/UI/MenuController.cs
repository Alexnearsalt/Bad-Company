using System;
using UnityEngine;

public class MenuController : MonoBehaviour
{
    //[SerializeField] private UIManager UiManager;
    [SerializeField] private SwitchPanel panel;
    [SerializeField] private Cursor cursor;

    private bool IsOpenMenuUI;
    private GameInput _gameInput;
    private CharacterController _controller;

    private void Start()
    {
        _controller = new CharacterController();
        _controller.Enable();
        Initialize(_controller);
    }

    private void Initialize(CharacterController controller)
    {
        _gameInput = new GameInput(controller);
        _gameInput.OpenMenuUi += OnOpenMenu;
    }


    private void OnEnable()
    {
        _gameInput.OpenMenuUi += OnOpenMenu;
    }

    private void OnDisable()
    {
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
        if (value)
            OpenMenu();
        else
            CloseMenu();
    }
}
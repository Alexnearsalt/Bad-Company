using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [SerializeField] private SwitchPanel panel;
    [SerializeField] private Cursor cursor;

    private bool IsOpenMenu, IsSceneLoaded, IsOpen;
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
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        _controller.Disable();
        _gameInput.OpenMenuUi -= OnOpenMenu;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => IsOpen = false;

    private static bool InGame()
    {
        return SceneLoader.Instance != null
               && SceneManager.GetActiveScene().name != SceneLoader.Instance.MenuScene;
    }

    private void OnOpenMenu(bool value)
    {
        if (!value || !InGame()) 
            return;
        if (IsOpen)
        {
            panel.OpenSettingsMenu();
            cursor.ShowCursor();
        }
        else
        {
            panel.CloseMenu();
            cursor.HideCursor();
        }
        IsOpen = !IsOpen;
    }
}
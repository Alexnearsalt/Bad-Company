using System;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using Scene = UnityEngine.SceneManagement.Scene;

public class UIManager : MonoBehaviour
{
    [SerializeField] private LobbyActions lobbyActions;
    [SerializeField] private SwitchPanel SwitchPanel;
    [SerializeField] private Cursor cursor;
    private CharacterController _controller;
    private GameInput _gameInput;
    public event Action<bool> OpenMenuUI;
    private bool IsOpnenMenu;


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


    private void OnOpenMenu(bool value)
    {
        OpenMenuUI?.Invoke(value);
        Debug.Log($"Open menu UI {value}");
        if(!IsOpnenMenu)
        {
            cursor.ShowCursor();
            IsOpnenMenu = true;
        }
        else
        {
            cursor.HideCursor();
            IsOpnenMenu = false;
        }
    }
}
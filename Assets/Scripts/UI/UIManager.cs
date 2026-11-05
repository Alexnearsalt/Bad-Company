using System;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public event Action<bool> OpenMenuUI;

    private CharacterController _controller;
    private GameInput _gameInput;

    private void Awake()
    {
        _controller = new CharacterController();
        _controller.Enable();
        Initialize(_controller);
    }

    private void Initialize(CharacterController controller)
    {
        _gameInput = new GameInput(controller);
        _gameInput.OpenMenuUi += OnOpenMenu;
        controller.Enable();
    }
    
    private void OnDestroy()
    {
        if (_gameInput != null)
            _gameInput.OpenMenuUi -= OnOpenMenu;

        _controller?.Disable();
        _controller?.Dispose();
    }

    private void OnOpenMenu(bool value)
    {
        OpenMenuUI?.Invoke(value);
    }
}
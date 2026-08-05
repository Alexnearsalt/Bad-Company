using System;
using UnityEngine;
using FishNet.Object;

public class CharacterManager : NetworkBehaviour
{
    public event Action<Vector2> KeyboardMove;
    public event Action<Vector2> MouseRotation;
    public event Action<bool> KeyboardJump;

    private CharacterController _controller;
    private GameplayGameInput _gameplayGameInput;

    private void Start()
    {
        _controller = new CharacterController();
        _controller.Enable();
        Initialize(_controller);
    }

    private void Initialize(CharacterController controller)
    {
        _gameplayGameInput = new GameplayGameInput(controller);
        _gameplayGameInput.KeyboardMove += OnInitMovement;
        _gameplayGameInput.MouseRotation += OnInitMouseRotate;
        _gameplayGameInput.KeyboardJump += OnInitJump;
    }

    private void OnInitMovement(Vector2 delta)
    {
        KeyboardMove?.Invoke(delta);
    }

    private void OnInitMouseRotate(Vector2 delta)
    {
        MouseRotation?.Invoke(delta);
    }

    private void OnInitJump(bool value)
    {
        KeyboardJump?.Invoke(value);
    }
}
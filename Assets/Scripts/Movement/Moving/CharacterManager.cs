using System;
using UnityEngine;
using FishNet.Object;

public class CharacterManager : NetworkBehaviour
{
    public event Action<Vector2> KeyboardMove;
    public event Action<Vector2> MouseRotation;
    public event Action<bool> KeyboardJump;
    public event Action<bool> PickUpKeyboard;
    public event Action<bool> DropKeyboard;
    public event Action<bool> OpenMenuKeyboard;
    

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
        _gameplayGameInput.PickUpKeyboard += OnInitPickUp;
        _gameplayGameInput.DropKeyboard += OnInitDrop;
        _gameplayGameInput.OpenMenuKeyboard += OnOpenMenu;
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

    private void OnInitPickUp(bool value)
    {
        PickUpKeyboard?.Invoke(value);
    }

    private void OnInitDrop(bool value)
    {
        DropKeyboard?.Invoke(value);
    }    
    private void OnOpenMenu(bool value)
    {
        OpenMenuKeyboard?.Invoke(value);
    }
}
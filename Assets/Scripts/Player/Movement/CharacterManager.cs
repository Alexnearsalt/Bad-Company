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
    public event Action<bool> OpenMenu;
    public event Action<int> SlotSelected;

    private CharacterController _controller;
    private GameInput _gameInput;


    private void Start()
    {
        _controller = new CharacterController();
        _controller.Enable();
        Initialize(_controller);
    }

    private void Initialize(CharacterController controller)
    {
        _gameInput = new GameInput(controller);
        _gameInput.KeyboardMove += OnInitMovement;
        _gameInput.MouseRotation += OnInitMouseRotate;
        _gameInput.KeyboardJump += OnInitJump;
        _gameInput.PickUpKeyboard += OnInitPickUp;
        _gameInput.DropKeyboard += OnInitDrop;
        _gameInput.OpenMenuUi += OnInitOpenMenu;
        _gameInput.SlotSelected += OnSlotSelected;
    }

    private void OnSlotSelected(int slot) => SlotSelected?.Invoke(slot);

    private void OnDestroy()
    {
        _controller?.Disable();
        _controller?.Dispose();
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
    private void OnInitOpenMenu(bool value)
    {
        OpenMenu?.Invoke(value);
    }
}
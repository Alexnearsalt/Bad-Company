using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput
{
    public event Action<Vector2> KeyboardMove;
    public event Action<Vector2> MouseRotation;
    public event Action<bool> KeyboardJump;
    public event Action<bool> PickUpKeyboard;
    public event Action<bool> DropKeyboard;
    public event Action<bool> OpenMenuUi;

    public GameInput(CharacterController controller)
    {
        controller.GamepayKeyboard.Keyboard.performed += OnMoving;
        controller.GamepayKeyboard.Mouse.performed += OnMouseRotation;
        
        // для ивентов с типом bool нужна отписка, на canceled нужен +
        controller.GamepayKeyboard.PickUp.performed += OnPickUp;
        controller.GamepayKeyboard.PickUp.canceled += OnPickUp;
        
        controller.GamepayKeyboard.OnDrop.performed += OnDrop;
        controller.GamepayKeyboard.OnDrop.canceled += OnDrop;

        controller.GamepayKeyboard.OnJump.performed += OnKeyboardJump;
        controller.GamepayKeyboard.OnJump.canceled += OnKeyboardJump;
        
        controller.UI.OpenMenu.performed += OnOpenMenu;
        controller.UI.OpenMenu.canceled += OnOpenMenu;
    }

    private void OnMoving(InputAction.CallbackContext ctx)
    {
        KeyboardMove?.Invoke(ctx.ReadValue<Vector2>());
    }

    private void OnMouseRotation(InputAction.CallbackContext ctx)
    {
        MouseRotation?.Invoke(ctx.ReadValue<Vector2>());
    }

    private void OnKeyboardJump(InputAction.CallbackContext ctx)
    {
        KeyboardJump?.Invoke(ctx.ReadValueAsButton());
    }

    private void OnPickUp(InputAction.CallbackContext ctx)
    {
        PickUpKeyboard?.Invoke(ctx.ReadValueAsButton());
    }

    private void OnDrop(InputAction.CallbackContext ctx)
    {
        DropKeyboard?.Invoke(ctx.ReadValueAsButton());
    }   
    private void OnOpenMenu(InputAction.CallbackContext ctx)
    {
        OpenMenuUi?.Invoke(ctx.ReadValueAsButton());
    }
}
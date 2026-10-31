using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameplayGameInput
{
    public event Action<Vector2> KeyboardMove;
    public event Action<Vector2> MouseRotation;
    public event Action<bool> KeyboardJump;
    public event Action<bool> PickUpKeyboard;
    public event Action<bool> DropKeyboard;
    public event Action<bool> OpenMenuKeyboard;

    public GameplayGameInput(CharacterController controller)
    {
        controller.KeyboarAmdMouse.Keyboar.performed += OnMoving;
        controller.KeyboarAmdMouse.Mouse.performed += OnMouseRotation;
        
        // для ивентов с типом bool нужна отписка
        controller.KeyboarAmdMouse.PickUp.performed += OnPickUp;
        controller.KeyboarAmdMouse.PickUp.canceled += OnPickUp;
        
        controller.KeyboarAmdMouse.OnDrop.performed += OnDrop;
        controller.KeyboarAmdMouse.OnDrop.canceled += OnDrop;

        controller.KeyboarAmdMouse.OnJump.performed += OnKeyboardJump;
        controller.KeyboarAmdMouse.OnJump.canceled -= OnKeyboardJump;
        
        controller.KeyboarAmdMouse.OpenMenu.performed += OnOpenMenu;
        controller.KeyboarAmdMouse.OpenMenu.canceled -= OnOpenMenu;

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
        OpenMenuKeyboard?.Invoke(ctx.ReadValueAsButton());
    }
}
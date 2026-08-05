using System;
using UnityEngine;
using FishNet.Object;
using UnityEngine.InputSystem;

public class GameplayGameInput
{
    public event Action<Vector2> KeyboardMove;
    public event Action<Vector2> MouseRotation;
    public event Action<bool> KeyboardJump;

    public GameplayGameInput(CharacterController controller)
    {
        controller.KeyboarAmdMouse.Keyboar.performed += OnMoving;
        controller.KeyboarAmdMouse.Mouse.performed += OnMouseRotation;
        
        // для ивентов с типом bool нужна отписка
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
}
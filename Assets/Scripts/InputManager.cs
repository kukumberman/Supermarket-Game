using System;
using Game.Domain;
using Injection;
using UnityEngine;

public enum InputType
{
    Mobile,
    Keyboard,
}

public sealed class InputManager
{
    public const KeyCode PickupItemKey = KeyCode.F;
    public const KeyCode ChangeInputKey = KeyCode.Q;
    public const KeyCode ToggleItemListKey = KeyCode.Tab;
    public const KeyCode GrabItemKey = KeyCode.E;
    public const KeyCode JumpKey = KeyCode.Space;

    public event Action OnInputTypeChanged;

    private const string KeyboardHorizontalAxisName = "Horizontal";
    private const string KeyboardVerticalAxisName = "Vertical";

    private const string MouseHorizontalAxisName = "Mouse X";
    private const string MouseVerticalAxisName = "Mouse Y";

    //todo - multiply axes by sensitivity (should be stored at GameModel and configured in game settings UI)
    [Inject] private GameModel _gameModel;

    private InputType _inputType;

    private Vector2 _input;
    private Vector2 _mouse;

    public InputType CurrentInputType => _inputType;

    public void SetInputType(InputType type)
    {
        if (_inputType != type)
        {
            _inputType = type;
            OnInputTypeChanged.SafeInvoke();
        }
    }

    public void UpdateKeyboardAndMouseValues()
    {
        _input.x = Input.GetAxisRaw(KeyboardHorizontalAxisName);
        _input.y = Input.GetAxisRaw(KeyboardVerticalAxisName);

        _mouse.x = Input.GetAxisRaw(MouseHorizontalAxisName);
        _mouse.y = Input.GetAxisRaw(MouseVerticalAxisName);
    }

    public void SetJoystickValues(Vector2 input, Vector2 mouse)
    {
        _input = input;
        _mouse = mouse;
    }

    public float Horizontal()
    {
        return _input.x;
    }

    public float Vertical()
    {
        return _input.y;
    }

    public float MouseX()
    {
        return _mouse.x;
    }

    public float MouseY()
    {
        return _mouse.y;
    }
}

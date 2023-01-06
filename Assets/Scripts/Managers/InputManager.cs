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
    public const KeyCode PauseKey = KeyCode.Escape;
    public const KeyCode InteractKey = KeyCode.F;
    public const KeyCode ChangeInputKey = KeyCode.Q;
    public const KeyCode ToggleItemListKey = KeyCode.Tab;
    public const KeyCode GrabItemKey = KeyCode.E;
    public const KeyCode JumpKey = KeyCode.Space;

    public event Action OnInputTypeChanged;

    private const string KeyboardHorizontalAxisName = "Horizontal";
    private const string KeyboardVerticalAxisName = "Vertical";

    private const string MouseHorizontalAxisName = "Mouse X";
    private const string MouseVerticalAxisName = "Mouse Y";

    [Inject] private GameModel _gameModel;

    private InputType _inputType;

    private Vector2 _input;
    private Vector2 _mouse;

    private bool _isMouseVisible = false;
    private bool _inputEnabled = true;

    public bool InputEnabled
    {
        get => _inputEnabled;
        set
        {
            _inputEnabled = value;
            if (!_inputEnabled)
            {
                _input.x = 0;
                _input.y = 0;

                _mouse.x = 0;
                _mouse.y = 0;
            }
        }
    }

    public bool MouseVisible
    {
        get => _isMouseVisible;
        set
        {
            _isMouseVisible = value;
            Cursor.lockState = _isMouseVisible ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = _isMouseVisible;
        }
    }

    public InputType CurrentInputType => _inputType;

    public void SetInputType(InputType type)
    {
        if (_inputType != type)
        {
            _inputType = type;

            var shouldHideMouse = _inputType == InputType.Keyboard;
            MouseVisible = !shouldHideMouse;

            OnInputTypeChanged.SafeInvoke();
        }
    }

    public void UpdateKeyboardAndMouseValues()
    {
        if (!InputEnabled)
        {
            return;
        }

        _input.x = Input.GetAxisRaw(KeyboardHorizontalAxisName);
        _input.y = Input.GetAxisRaw(KeyboardVerticalAxisName);

        _mouse.x = Input.GetAxisRaw(MouseHorizontalAxisName);
        _mouse.y = Input.GetAxisRaw(MouseVerticalAxisName);
    }

    public void SetJoystickValues(Vector2 input, Vector2 mouse)
    {
        if (!InputEnabled)
        {
            return;
        }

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
        return _mouse.x * _gameModel.Settings.LookSensitivity;
    }

    public float MouseY()
    {
        return _mouse.y * _gameModel.Settings.LookSensitivity;
    }
}

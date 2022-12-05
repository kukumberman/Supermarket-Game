using Game.Domain;
using Game.UI;
using Injection;
using UnityEngine;

public enum InputType
{
    Mobile,
    Keyboard,
}

public class InputManager
{
    private const string KeyboardHorizontalAxisName = "Horizontal";
    private const string KeyboardVerticalAxisName = "Vertical";

    private const string MouseHorizontalAxisName = "Mouse X";
    private const string MouseVerticalAxisName = "Mouse Y";

    //todo - multiply axes by sensitivity (should be stored at GameModel and configured in game settings UI)
    [Inject] private GameModel _gameModel;
    [Inject] private GameView _gameView;

    private InputType _inputType;

    private Vector2 _input;
    private Vector2 _mouse;

    public void SetInputType(InputType type)
    {
        _inputType = type;
    }

    public void DoUpdate()
    {
        if (_inputType == InputType.Mobile)
        {
            _input.x = _gameView.MoveJoystick.Horizontal;
            _input.y = _gameView.MoveJoystick.Vertical;

            _mouse.x = _gameView.InvisibleJoystick.Horizontal;
            _mouse.y = _gameView.InvisibleJoystick.Vertical;
        }
        else
        {
            _input.x = Input.GetAxisRaw(KeyboardHorizontalAxisName);
            _input.y = Input.GetAxisRaw(KeyboardVerticalAxisName);

            _mouse.x = Input.GetAxisRaw(MouseHorizontalAxisName);
            _mouse.y = Input.GetAxisRaw(MouseVerticalAxisName);
        }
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

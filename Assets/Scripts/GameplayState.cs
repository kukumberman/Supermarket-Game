using Game.Core;
using Game.Level;
using Game.States;
using Injection;
using UnityEngine;

public class GameplayState : GameState
{
    private const KeyCode ChangeInputKey = KeyCode.Q;
    private const KeyCode PickupItemKey = KeyCode.F;

    [Inject] private LevelView _levelView;
    [Inject] private InputManager _inputManager;
    [Inject] private Timer _timer;

    private Vector3 _moveDirection;
    private Vector3 _velocity;
    private float _pitch;
    private float _yaw;

    //test
    private float _speed = 2;

    private float _pickupDistance = 2;
    private PickableItemView _pickableItemTarget;

    private PlayerController _player;

    private Vector3 _screenCenter;
    private Ray _ray;

    //test
    private bool _isMouseLocked = false;

    private InputType[] _inputTypes = new InputType[] { InputType.Keyboard, InputType.Mobile };
    private int _currentInputTypeIndex;

    public override void Initialize()
    {
        _inputManager.SetInputType(_inputTypes[_currentInputTypeIndex]);

        _player = new PlayerController(_levelView.PlayerView);

        _timer.TICK += Timer_TICK;
    }

    public override void Dispose()
    {
        _timer.TICK -= Timer_TICK;
    }

    private void Timer_TICK()
    {
        if (Input.GetKeyDown(ChangeInputKey))
        {
            _currentInputTypeIndex = (_currentInputTypeIndex + 1) % _inputTypes.Length;

            _inputManager.SetInputType(_inputTypes[_currentInputTypeIndex]);
        }

        _inputManager.DoUpdate();

        HandleMovement();
        HandlePickup();
    }

    //test
    private void UpdateMouseState()
    {
        Cursor.lockState = _isMouseLocked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = _isMouseLocked;
    }

    private void HandleMovement()
    {
        _moveDirection.x = _inputManager.Horizontal();
        _moveDirection.z = _inputManager.Vertical();

        _pitch -= _inputManager.MouseY();
        _yaw += _inputManager.MouseX();

        _pitch = Mathf.Clamp(_pitch, -90, 90);

        _velocity = _moveDirection * _speed * Time.deltaTime;

        _player.Move(_velocity);
        _player.SetRotationEuler(_pitch, _yaw);
    }

    private void HandlePickup()
    {
        _screenCenter.x = Screen.width * 0.5f;
        _screenCenter.y = Screen.height * 0.5f;

        _ray = _player.View.Camera.ScreenPointToRay(_screenCenter);

        _pickableItemTarget = null;

        for (int i = 0, length = _levelView.PickableItems.Count; i < length; i++)
        {
            var item = _levelView.PickableItems[i];

            if (!item.gameObject.activeSelf)
            {
                continue;
            }

            if (item.Collider.Raycast(_ray, out var hit, _pickupDistance))
            {
                _pickableItemTarget = item;
            }
        }

        if (Input.GetKeyDown(PickupItemKey))
        {
            if (_pickableItemTarget != null)
            {
                _pickableItemTarget.gameObject.SetActive(false);
            }
        }

        var color = _pickableItemTarget != null ? Color.green : Color.red;
        Debug.DrawLine(_ray.origin, _ray.origin + _ray.direction * _pickupDistance, color);
    }
}

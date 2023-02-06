using UnityEngine;

public sealed class PlayerController : MonoBehaviour, IPlayerController
{
    [SerializeField]
    private PlayerView _view;

    private Vector3 _headEuler;
    private Vector3 _bodyEuler;

    private Vector3 _moveDirection;
    private Vector3 _velocity;
    private float _pitch;
    private float _yaw;

    public Camera Camera => _view.Camera;

    public void MoveInput(Vector2 newMoveDirection)
    {
        _moveDirection.x = newMoveDirection.x;
        _moveDirection.z = newMoveDirection.y;
        _moveDirection = _view.transform.TransformDirection(_moveDirection);

        _velocity = _moveDirection * _view.Speed * Time.deltaTime;
        _view.CharacterController.Move(_velocity);
    }

    public void LookInput(Vector2 newLookDirection)
    {
        _pitch -= newLookDirection.y;
        _yaw += newLookDirection.x;

        _pitch = Mathf.Clamp(_pitch, -90, 90);

        _headEuler.x = _pitch;
        _bodyEuler.y = _yaw;

        _view.transform.eulerAngles = _bodyEuler;
        _view.Head.localEulerAngles = _headEuler;
    }

    public void JumpInput(bool newJumpState)
    {

    }

    public void SprintInput(bool newSprintState)
    {

    }

    public void Initialize(Vector3 position)
    {
        _view.CharacterController.enabled = false;
        transform.position = position;
        _view.CharacterController.enabled = true;

        _view.Head.localEulerAngles = Vector3.zero;
    }
}

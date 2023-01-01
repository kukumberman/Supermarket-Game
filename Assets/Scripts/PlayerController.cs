using UnityEngine;

public class PlayerController
{
    private readonly PlayerView _view;

    private Vector3 _headEuler;
    private Vector3 _bodyEuler;

    public PlayerView View => _view;

    public float Speed => _view.Speed;

    public PlayerController(PlayerView view)
    {
        _view = view;
    }

    public void Move(Vector3 velocity)
    {
        _view.CharacterController.Move(velocity);
    }

    public void SetRotationEuler(float pitch, float yaw)
    {
        _headEuler.x = pitch;
        _bodyEuler.y = yaw;

        _view.transform.eulerAngles = _bodyEuler;
        _view.Head.localEulerAngles = _headEuler;
    }
}

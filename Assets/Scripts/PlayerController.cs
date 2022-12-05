using UnityEngine;

public class PlayerController
{
    private readonly PlayerView _view;

    private Vector3 _headEuler;
    private Vector3 _bodyEuler;

    public PlayerView View => _view;

    public PlayerController(PlayerView view)
    {
        _view = view;
    }

    public void Move(Vector3 velocity)
    {
        _view.transform.Translate(velocity, Space.Self);
    }

    public void SetRotationEuler(float pitch, float yaw)
    {
        _headEuler.x = pitch;
        _bodyEuler.y = yaw;

        _view.transform.eulerAngles = _bodyEuler;
        _view.Head.localEulerAngles = _headEuler;
    }
}

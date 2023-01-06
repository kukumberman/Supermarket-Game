using UnityEngine;

public sealed class DoorView : MonoBehaviour
{
    [SerializeField]
    private float _maxAngle;

    [SerializeField]
    private Transform _pivot;

    public void OpenBy(GameObject interactor)
    {
        var dir = transform.position - interactor.transform.position;
        var dot = Vector3.Dot(transform.forward, dir.normalized);
        var sign = Mathf.Sign(dot);
        var angle = _maxAngle * sign;
        RotateTowards(angle);
    }

    public void Close()
    {
        RotateTowards(0);
    }

    public void OpenForward()
    {
        RotateTowards(_maxAngle);
    }

    public void OpenBackward()
    {
        RotateTowards(-1 * _maxAngle);
    }

    private void RotateTowards(float angle)
    {
        _pivot.rotation = Quaternion.Euler(0, angle, 0);
    }
}

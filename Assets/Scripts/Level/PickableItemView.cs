using UnityEngine;

public class PickableItemView : MonoBehaviour
{
    [SerializeField]
    public ItemType ItemType;

    [SerializeField]
    private Rigidbody _rigidbody;

    public void BeginGrab()
    {
        _rigidbody.useGravity = false;
    }

    public void EndGrab()
    {
        _rigidbody.useGravity = true;
    }

    public void MoveTowards(Vector3 targetPosition)
    {
        var dumpSpeed = 0.2f;
        targetPosition = Vector3.Lerp(_rigidbody.position, targetPosition, dumpSpeed);
        _rigidbody.MovePosition(targetPosition);
    }
}

using UnityEngine;

public class PickableItemView : MonoBehaviour
{
    [SerializeField]
    public ItemType ItemType;

    [SerializeField]
    private Rigidbody _rigidbody;

    private const int _layerDefault = 0;
    private int _layerIgnorePlayer;

    private void Awake()
    {
        //test - by default object layer is set to ignore collision between item and player (physics matrix)
        //player collides with item when item is idling in level, but dont collide when player grabs it
        
        _layerIgnorePlayer = gameObject.layer;
        gameObject.layer = _layerDefault;
    }

    public void BeginGrab()
    {
        _rigidbody.useGravity = false;
        gameObject.layer = _layerIgnorePlayer;
    }

    public void EndGrab()
    {
        _rigidbody.useGravity = true;
        gameObject.layer = _layerDefault;
    }

    public void MoveTowards(Vector3 targetPosition)
    {
        var dumpSpeed = 0.2f;
        targetPosition = Vector3.Lerp(_rigidbody.position, targetPosition, dumpSpeed);
        _rigidbody.MovePosition(targetPosition);
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

public class InvisibleJoystickView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IDragHandler
{
    private Vector3 _clickedPosition = Vector3.zero;
    private Vector3 _draggingPosition = Vector3.zero;

    private bool _active;
    private Vector2 _direction;

    public float Horizontal => _direction.x;
    public float Vertical => _direction.y;

    public void OnPointerDown(PointerEventData eventData)
    {
        _active = true;
        _clickedPosition = eventData.position;
        _draggingPosition = eventData.position;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _active = false;
        _direction.x = 0;
        _direction.y = 0;
    }

    public void OnDrag(PointerEventData eventData)
    {
        _draggingPosition = eventData.position;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
    }

    private void Update()
    {
        if (_active)
        {
            Vector3 diff = _clickedPosition - _draggingPosition;
            //test - direction normalization
            diff.x /= Screen.width;
            diff.y /= Screen.height;

            //test - rotates for 360 degrees when dragging from beginning to end of entire screen dimension
            var sensitivityInAngles = 360;
            diff.x *= sensitivityInAngles;
            diff.y *= sensitivityInAngles;

            _clickedPosition = _draggingPosition;

            _direction.x = -diff.x;
            _direction.y = -diff.y;
        }
    }
}

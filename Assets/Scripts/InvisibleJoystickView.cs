using UnityEngine;
using UnityEngine.EventSystems;

public class InvisibleJoystickView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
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
        _clickedPosition = Input.mousePosition;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _active = false;
        _direction.x = 0;
        _direction.y = 0;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
    }

    private void Update()
    {
        if (_active)
        {
            _draggingPosition = Input.mousePosition;

            Vector3 diff = _clickedPosition - _draggingPosition;
            _clickedPosition = _draggingPosition;

            _direction.x = -diff.x;
            _direction.y = -diff.y;
        }
    }
}

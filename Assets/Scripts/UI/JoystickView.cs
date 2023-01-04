using UnityEngine;
using UnityEngine.EventSystems;

public class JoystickView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [SerializeField]
    private RectTransform _joystickBackground = null;

    [SerializeField]
    private RectTransform _joystickHandle = null;

    private Vector2 _joystickSize = Vector2.zero;
    private Vector2 _joystickStartPosition = Vector2.zero;

    private Vector2 _direction = Vector2.zero;
    
    public float Horizontal => _direction.x;
    public float Vertical => _direction.y;

    private void Start()
    {
        _joystickSize = _joystickBackground.sizeDelta;
        _joystickStartPosition = _joystickBackground.anchoredPosition;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _joystickBackground.position = eventData.position;
    }

    public virtual void OnPointerUp(PointerEventData eventData)
    {
        _direction = Vector2.zero;
        _joystickHandle.anchoredPosition = _direction;

        _joystickBackground.anchoredPosition = _joystickStartPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_joystickBackground, eventData.position, eventData.pressEventCamera, out var pos))
        {
            _direction = new Vector2(pos.x / _joystickSize.x, pos.y / _joystickSize.y) * 2;
            _direction.x = Mathf.Clamp(_direction.x, -1, 1);
            _direction.y = Mathf.Clamp(_direction.y, -1, 1);

            if (_direction.magnitude > 1)
            {
                _direction.Normalize();
            }

            Vector2 finalPosition = _direction * _joystickSize / 3;
            _joystickHandle.anchoredPosition = finalPosition;
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

public class JoystickView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [SerializeField]
    private RectTransform _joystickBackground = null;

    [SerializeField]
    private RectTransform _joystickHandle = null;

    private Vector2 _joystickStartPosition = Vector2.zero;

    private Vector2 _direction = Vector2.zero;
    
    public float Horizontal => _direction.x;
    public float Vertical => _direction.y;

    private void Start()
    {
        _joystickStartPosition = _joystickBackground.anchoredPosition;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.pressEventCamera != null)
        {
            // used when Canvas.renderMode == RenderMode.ScreenSpaceCamera

            //bottom left 0,0
            //top right 1,1

            Vector2 pos = eventData.pressEventCamera.ScreenToViewportPoint(eventData.position);
            pos *= 2;
            pos -= Vector2.one;

            var canvas = GetComponentInParent<Canvas>();
            var canvasSize = canvas.pixelRect.size / canvas.scaleFactor;

            pos.x *= canvasSize.x * 0.5f;
            pos.y *= canvasSize.y * 0.5f;

            pos += GetPivotCorrectionOffset();

            _joystickBackground.localPosition = pos;
        }
        else
        {
            _joystickBackground.position = eventData.position;
        }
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
            pos += GetPivotCorrectionOffset();

            var sizeDelta = _joystickBackground.sizeDelta;

            _direction = new Vector2(pos.x / sizeDelta.x, pos.y / sizeDelta.y) * 2;
            _direction.x = Mathf.Clamp(_direction.x, -1, 1);
            _direction.y = Mathf.Clamp(_direction.y, -1, 1);

            if (_direction.magnitude > 1)
            {
                _direction.Normalize();
            }

            Vector2 finalPosition = _direction * sizeDelta / 3;
            _joystickHandle.anchoredPosition = finalPosition;
        }
    }

    private Vector2 GetPivotCorrectionOffset()
    {
        // calculate offset to apply corrent position when pivot != (0.5, 0.5)
        var pivot = _joystickBackground.pivot * (Vector2.one * 2) - Vector2.one;
        var offset = pivot * _joystickBackground.sizeDelta * 0.5f;
        return offset;
    }
}

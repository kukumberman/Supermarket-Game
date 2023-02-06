using UnityEngine;

public class SelectableScaleModifier : MonoBehaviour, ISelectable
{
    [SerializeField]
    private float _scaleMultiplier;

    private Vector3 _originalScale;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    public void Select()
    {
        transform.localScale = _originalScale * _scaleMultiplier;
    }

    public void Deselect()
    {
        transform.localScale = _originalScale;
    }
}

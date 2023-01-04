using UnityEngine;
using UnityEngine.Events;

public class InteractableItemView : MonoBehaviour
{
    [SerializeField]
    private UnityEvent OnInteract;

    private Vector3 _originalScale;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    public virtual void Select()
    {
        transform.localScale = _originalScale * 1.1f;
    }

    public virtual void Deselect()
    {
        transform.localScale = _originalScale;
    }

    public virtual void Interact()
    {
        OnInteract.Invoke();
    }
}

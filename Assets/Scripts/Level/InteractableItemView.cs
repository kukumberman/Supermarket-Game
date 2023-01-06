using UnityEngine;
using UnityEngine.Events;

public class InteractableItemView : MonoBehaviour
{
    [SerializeField]
    private UnityEvent OnInteract;

    public virtual void Select()
    {
        foreach (var item in GetSelectables())
        {
            item.Select();
        }
    }

    public virtual void Deselect()
    {
        foreach (var item in GetSelectables())
        {
            item.Deselect();
        }
    }

    public virtual void Interact()
    {
        OnInteract.Invoke();
    }

    public virtual void Interact(InteractManager interactor)
    {
        Interact();
    }

    private ISelectable[] GetSelectables()
    {
        return GetComponents<ISelectable>();
    }
}

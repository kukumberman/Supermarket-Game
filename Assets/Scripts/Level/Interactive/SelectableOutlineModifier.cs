using UnityEngine;

[RequireComponent(typeof(Outline))]
public sealed class SelectableOutlineModifier : MonoBehaviour, ISelectable
{
    private Outline _outline;

    private void Awake()
    {
        _outline = GetComponent<Outline>();
    }

    public void Select()
    {
        _outline.enabled = true;
    }

    public void Deselect()
    {
        _outline.enabled = false;
    }
}

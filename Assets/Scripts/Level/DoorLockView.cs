using UnityEngine;

public sealed class DoorLockView : InteractableItemView
{
    [SerializeField]
    private DoorView _door;

    private bool _isOpen = false;

    public override void Interact(GameObject interactor)
    {
        base.Interact(interactor);

        _isOpen = !_isOpen;

        if (_isOpen)
        {
            _door.OpenBy(interactor);
        }
        else
        {
            _door.Close();
        }
    }
}

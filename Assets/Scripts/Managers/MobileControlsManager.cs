using System;

public enum MobileButtonActionType
{
    Interact,
    Grab,
    ShoppingList,
    Jump,
}

public sealed class MobileControlsManager
{
    public event Action<MobileButtonActionType> OnActionButtonClicked;

    public void DispatchClickAction(MobileButtonActionType actionType)
    {
        OnActionButtonClicked.SafeInvoke(actionType);
    }
}

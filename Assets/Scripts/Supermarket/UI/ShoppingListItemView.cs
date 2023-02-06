using Core;
using UnityEngine;
using TMPro;

public sealed class ShoppingListItemModel : Observable
{
    public ItemToPickup RefToItem;

    public string Name;
    public int Amount;
    public bool IsCompleted;
}

public sealed class ShoppingListItemView : BehaviourWithModel<ShoppingListItemModel>
{
    [SerializeField]
    private TextMeshProUGUI _txtName;

    [SerializeField]
    private GameObject _containerCompleted;

    protected override void OnModelChanged(ShoppingListItemModel model)
    {
        _txtName.text = GetDisplayName();
        _containerCompleted.SetActive(model.IsCompleted);
    }

    private string GetDisplayName()
    {
        var itemName = Model.Name;
        var currentAmount = Model.RefToItem.CurrentAmount;
        var amountNeeded = Model.RefToItem.CfgItem.AmountNeeded;

        return amountNeeded > 1 ? $"{itemName} ({currentAmount} / {amountNeeded})" : itemName;
    }
}

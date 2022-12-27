using System.Collections.Generic;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using UnityEngine;

public sealed class ShoppingListModel : Observable
{
    public List<ShoppingListItemModel> ItemModels;
}

public sealed class ShoppingListView : BaseHudWithModel<ShoppingListModel>
{
    [SerializeField]
    private ShoppingListItemView _itemPrefab;

    [SerializeField]
    private Transform _itemsParent;

    protected override void OnEnable()
    {

    }

    protected override void OnDisable()
    {

    }

    protected override void OnApplyModel(ShoppingListModel model)
    {
        _itemsParent.DestroyChildrens();

        for (int i = 0, length = model.ItemModels.Count; i < length; i++)
        {
            var item = Instantiate(_itemPrefab, _itemsParent);
            item.Model = model.ItemModels[i];
        }
    }

    protected override void OnModelChanged(ShoppingListModel model)
    {

    }
}

public sealed class ShoppingListMediator : Mediator<ShoppingListView>
{
    [Inject] private PickupManager _pickupManager;

    private ShoppingListModel _model;

    protected override void Show()
    {
        _pickupManager.OnItemPickup += PickupManager_OnItemPickup;
        _pickupManager.OnItemListGenerated += PickupManager_OnItemListGenerated;

        _model = GenerateModel();
        _view.Model = _model;
    }

    protected override void Hide()
    {
        _pickupManager.OnItemPickup -= PickupManager_OnItemPickup;
        _pickupManager.OnItemListGenerated -= PickupManager_OnItemListGenerated;
    }

    private void PickupManager_OnItemListGenerated()
    {
        _model = GenerateModel();
        _view.Model = _model;
    }

    private void PickupManager_OnItemPickup()
    {
        for (int i = 0, length = _model.ItemModels.Count; i < length; i++)
        {
            var itemModel = _model.ItemModels[i];
            itemModel.IsCompleted = itemModel.RefToItem.IsCompleted();
            itemModel.SetChanged();
        }
    }

    private ShoppingListModel GenerateModel()
    {
        var itemModels = new List<ShoppingListItemModel>();

        for (int i = 0, length = _pickupManager.CurrentItemList.Count; i < length; i++)
        {
            var itemToPickup = _pickupManager.CurrentItemList[i];

            itemModels.Add(new ShoppingListItemModel
            {
                RefToItem = itemToPickup,
                Name = itemToPickup.CfgItem.ItemType.ToString(),
                Amount = itemToPickup.CfgItem.AmountNeeded,
                IsCompleted = itemToPickup.IsCompleted(),
            });
        }

        return new ShoppingListModel
        {
            ItemModels = itemModels
        };
    }
}

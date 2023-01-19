using System;
using System.Linq;
using Game.Config;
using Injection;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

public sealed class ConfigItemToPickup
{
    [JsonConverter(typeof(StringEnumConverter))]
    public ItemType ItemType;
    public int AmountNeeded;

    public override string ToString()
    {
        return $"{ItemType} {AmountNeeded}";
    }
}

public sealed class ItemToPickup
{
    public ConfigItemToPickup CfgItem;
    public int CurrentAmount;

    public bool IsCompleted()
    {
        return CfgItem.AmountNeeded == CurrentAmount;
    }
}

//test - todo - rename to ShoppingListManager
public sealed class PickupManager
{
    public event Action OnItemListGenerated;
    public event Action OnItemPickup;

    [Inject] private GameConfig _gameConfig;
    [Inject] private InteractManager _interactManager;

    private int _currentListIndex = 0;

    public readonly List<ItemToPickup> CurrentItemList = new List<ItemToPickup>();

    public void Initialize()
    {
        var cfgItems = _gameConfig.ItemLists[_currentListIndex];
        FillItemList(cfgItems);

        _interactManager.OnInteracted += InteractableManager_OnInteracted;
    }

    public void Dispose()
    {
        _interactManager.OnInteracted -= InteractableManager_OnInteracted;

        CurrentItemList.Clear();
    }

    private void InteractableManager_OnInteracted(InteractableItemView interactableItem)
    {
        if (!interactableItem.TryGetComponent<PickableItemView>(out var pickableItem))
        {
            return;
        }

        CheckForShoppingListProgress(pickableItem);

        OnItemPickup.SafeInvoke();

        CheckIfShoppingListCompleted();
    }

    private void FillItemList(List<ConfigItemToPickup> cfgItems)
    {
        CurrentItemList.Clear();

        for (int i = 0; i < cfgItems.Count; i++)
        {
            var item = new ItemToPickup
            {
                CfgItem = cfgItems[i],
                CurrentAmount = 0
            };
            CurrentItemList.Add(item);
        }
    }

    private void CheckForShoppingListProgress(PickableItemView pickableItem)
    {
        var itemType = pickableItem.ItemType;
        var candidate = CurrentItemList.Find(item => item.CfgItem.ItemType == itemType);

        if (candidate != null && !candidate.IsCompleted())
        {
            candidate.CurrentAmount += 1;
        }
    }

    private void CheckIfShoppingListCompleted()
    {
        var allCompleted = CurrentItemList.All(item => item.IsCompleted());
        if (allCompleted)
        {
            _currentListIndex = (_currentListIndex + 1) % _gameConfig.ItemLists.Count;
            var cfgItems = _gameConfig.ItemLists[_currentListIndex];

            FillItemList(cfgItems);

            OnItemListGenerated.SafeInvoke();
        }
    }
}

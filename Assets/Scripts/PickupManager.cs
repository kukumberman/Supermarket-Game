using System;
using System.Linq;
using Game.Config;
using Injection;
using System.Collections.Generic;
using UnityEngine;
using Game.Core;

public enum ItemType
{
    Apple,
    Pivas,
    Vodka,
}

public sealed class ConfigItemToPickup
{
    public ItemType ItemType;
    public int AmountNeeded;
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

public sealed class PickupManager
{
    public event Action OnItemListGenerated;
    public event Action OnItemPickup;

    public event Action<bool> OnGrabAvailable;
    public event Action OnGrabBegin;
    public event Action OnGrabEnd;

    [Inject] private GameConfig _gameConfig;
    [Inject] private InteractManager _interactManager;
    [Inject] private Timer _timer;

    private bool _isGrabbing = false;
    private PickableItemView _pickableItemTarget;

    private int _currentListIndex = 0;

    public readonly List<ItemToPickup> CurrentItemList = new List<ItemToPickup>();

    public void Init()
    {
        CurrentItemList.Clear();

        var cfgItems = _gameConfig.ItemLists[_currentListIndex];
        FillItemList(cfgItems);

        _interactManager.OnInteracted += InteractableManager_OnInteracted;
        _interactManager.OnInteractAvailable += InteractManager_OnInteractAvailable;

        _timer.FIXED_TICK += Timer_FIXED_TICK;
    }

    public void TryGrab()
    {
        _isGrabbing = !_isGrabbing;

        if (_isGrabbing)
        {
            var hasTarget = IsGrabAvailable();

            if (hasTarget)
            {
                _pickableItemTarget.BeginGrab();

                OnGrabBegin.SafeInvoke();
            }
            else
            {
                _isGrabbing = false;
            }
        }

        if (!_isGrabbing && _pickableItemTarget != null)
        {
            _pickableItemTarget.EndGrab();

            OnGrabEnd.SafeInvoke();
        }
    }

    public bool IsGrabbing()
    {
        return _isGrabbing;
    }

    public bool IsGrabAvailable()
    {
        _pickableItemTarget = null;

        if (!_interactManager.IsInteractAvailable())
        {
            return false;
        }

        var interactableItem = _interactManager.GetInteractableItem();

        if (!interactableItem.TryGetComponent<PickableItemView>(out var pickableItem))
        {
            return false;
        }

        _pickableItemTarget = pickableItem;

        return true;
    }

    private void Timer_FIXED_TICK()
    {
        if (_isGrabbing)
        {
            var targetPosition = _interactManager.GetPoint();
            _pickableItemTarget.MoveTowards(targetPosition);
        }
    }

    private void InteractableManager_OnInteracted(InteractableItemView interactableItem)
    {
        if (!interactableItem.TryGetComponent<PickableItemView>(out var pickableItem))
        {
            return;
        }

        pickableItem.gameObject.SetActive(false);

        CheckForShoppingListProgress(pickableItem);

        OnItemPickup.SafeInvoke();

        CheckIfShoppingListCompleted();
    }

    private void InteractManager_OnInteractAvailable(bool isInteractAvailable)
    {
        OnGrabAvailable.SafeInvoke(IsGrabAvailable());
    }

    private void FillItemList(List<ConfigItemToPickup> cfgItems)
    {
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
            CurrentItemList.Clear();

            _currentListIndex = (_currentListIndex + 1) % _gameConfig.ItemLists.Count;
            var cfgItems = _gameConfig.ItemLists[_currentListIndex];

            FillItemList(cfgItems);

            OnItemListGenerated.SafeInvoke();
        }
    }
}

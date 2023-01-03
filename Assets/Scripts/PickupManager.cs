using System;
using System.Linq;
using Game.Config;
using Game.Level;
using Injection;
using System.Collections.Generic;
using UnityEngine;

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

    public event Action<bool> OnGrabStateChanged;
    public event Action<bool> OnPickupStateChanged;

    [Inject] private PlayerController _player;
    [Inject] private LevelView _levelView;
    [Inject] private GameConfig _gameConfig;

    private float _pickupDistance = 2;
    private PickableItemView _pickableItemTarget;
    private Vector3 _screenCenter;
    private Ray _ray;

    private bool _pickupAvailableLastFrame = false;
    private bool _isGrabbing = false;
    private float _grabDistance;

    private int _currentListIndex = 0;

    public readonly List<ItemToPickup> CurrentItemList = new List<ItemToPickup>();

    public void Init()
    {
        CurrentItemList.Clear();

        var cfgItems = _gameConfig.ItemLists[_currentListIndex];
        FillItemList(cfgItems);
    }

    public void DoUpdate()
    {
        _screenCenter.x = Screen.width * 0.5f;
        _screenCenter.y = Screen.height * 0.5f;

        _ray = _player.View.Camera.ScreenPointToRay(_screenCenter);

        if (!_isGrabbing)
        {
            HandlePickup();
        }
    }

    public void DoFixedUpdate()
    {
        if (_isGrabbing)
        {
            var targetPosition = _ray.GetPoint(_grabDistance);
            _pickableItemTarget.MoveTowards(targetPosition);
        }
    }

    public void TryPickup()
    {
        if (_pickableItemTarget != null)
        {
            if (_isGrabbing)
            {
                _pickableItemTarget.EndGrab();
                _isGrabbing = false;

                OnGrabStateChanged.SafeInvoke(false);
            }

            _pickableItemTarget.gameObject.SetActive(false);

            CheckForShoppingListProgress();

            OnItemPickup.SafeInvoke();

            CheckIfShoppingListCompleted();
        }
    }

    public void TryGrab()
    {
        _isGrabbing = !_isGrabbing;

        if (_isGrabbing)
        {
            HandlePickup();

            if (_pickableItemTarget != null)
            {
                _pickableItemTarget.BeginGrab();
            }
            else
            {
                _isGrabbing = false;
            }
        }
        else
        {
            _pickableItemTarget.EndGrab();
        }

        OnGrabStateChanged.SafeInvoke(_isGrabbing);
    }

    public bool IsPickupAvailable()
    {
        return _pickableItemTarget != null;
    }

    private void HandlePickup()
    {
        _pickableItemTarget = null;
        _grabDistance = 0;

        if (Physics.Raycast(_ray, out var hit, _pickupDistance, _levelView.PickableItemLayerMask))
        {
            var candidate = hit.collider.gameObject;
            
            if (candidate.TryGetComponent<PickableItemView>(out var pickableItem))
            {
                _pickableItemTarget = pickableItem;
                _grabDistance = hit.distance;
            }
        }

        var pickupAvailableCurrentFrame = IsPickupAvailable();

        if (pickupAvailableCurrentFrame != _pickupAvailableLastFrame)
        {
            _pickupAvailableLastFrame = pickupAvailableCurrentFrame;
            OnPickupStateChanged.SafeInvoke(pickupAvailableCurrentFrame);
        }

        var color = _pickableItemTarget != null ? Color.green : Color.red;
        Debug.DrawLine(_ray.origin, _ray.origin + _ray.direction * _pickupDistance, color);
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

    private void CheckForShoppingListProgress()
    {
        var itemType = _pickableItemTarget.ItemType;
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

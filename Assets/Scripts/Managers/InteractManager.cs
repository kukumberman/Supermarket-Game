using System;
using UnityEngine;
using Injection;
using Game.Level;

public sealed class InteractManager
{
    public event Action<bool> OnInteractAvailable;
    public event Action<InteractableItemView> OnInteracted;

    [Inject] private IPlayerController _player;
    [Inject] private GameObject _playerGameObject;
    [Inject] private LevelView _levelView;

    private float _interactDistance = 2;

    private Vector3 _screenCenter;
    private Ray _ray;

    private InteractableItemView _interactableItemTarget;
    private bool _interactAvailableLastFrame = false;
    private float _cachedInteractDistance;

    public void DoUpdate()
    {
        _screenCenter.x = Screen.width * 0.5f;
        _screenCenter.y = Screen.height * 0.5f;

        _ray = _player.Camera.ScreenPointToRay(_screenCenter);
    }

    public void TryInteract()
    {
        if (_interactableItemTarget != null)
        {
            _interactableItemTarget.Interact(_playerGameObject);

            OnInteracted.SafeInvoke(_interactableItemTarget);
        }
    }

    public bool IsInteractAvailable()
    {
        return _interactableItemTarget != null;
    }

    public InteractableItemView GetInteractableItem()
    {
        return _interactableItemTarget;
    }

    public Vector3 GetPoint()
    {
        return _ray.GetPoint(_cachedInteractDistance);
    }

    public void FindNewTarget()
    {
        _cachedInteractDistance = 0;

        if (Physics.Raycast(_ray, out var hit, _interactDistance, _levelView.InteractableItemLayerMask))
        {
            _cachedInteractDistance = hit.distance;

            var candidate = hit.collider.gameObject;

            if (candidate.TryGetComponent<InteractableItemView>(out var interactableItem))
            {
                if (_interactableItemTarget != interactableItem)
                {
                    if (_interactableItemTarget != null)
                    {
                        _interactableItemTarget.Deselect();
                    }

                    _interactableItemTarget = interactableItem;
                    _interactableItemTarget.Select();
                }
            }
        }
        else
        {
            if (_interactableItemTarget != null)
            {
                _interactableItemTarget.Deselect();
                _interactableItemTarget = null;
            }
        }

        var interactAvailableCurrentFrame = _interactableItemTarget != null;

        if (interactAvailableCurrentFrame != _interactAvailableLastFrame)
        {
            _interactAvailableLastFrame = interactAvailableCurrentFrame;
            OnInteractAvailable.SafeInvoke(interactAvailableCurrentFrame);
        }

        var color = _interactableItemTarget != null ? Color.green : Color.red;
        Debug.DrawLine(_ray.origin, _ray.origin + _ray.direction * _interactDistance, color);
    }
}

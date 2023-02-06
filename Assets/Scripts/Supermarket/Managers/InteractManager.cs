using System;
using UnityEngine;

public interface IInteractor
{
    Vector3 Position { get; }
}

public sealed class InteractManager : IInteractor
{
    public event Action<bool> OnInteractAvailable;
    public event Action<InteractableItemView> OnInteracted;

    public event Action<bool> OnGrabAvailable;
    public event Action OnGrabBegin;
    public event Action OnGrabEnd;

    private readonly GameObject _interactor;
    private readonly Camera _camera;
    private readonly LayerMask _interactableLayerMask;

    private readonly float _interactDistance = 2;

    private bool _isGrabbing = false;

    private Vector3 _screenCenter;
    private Ray _ray;

    private PickableItemView _pickableItemTarget;
    private InteractableItemView _interactableItemTarget;
    private bool _interactAvailableLastFrame = false;
    private float _cachedInteractDistance;

    public Vector3 Position => _interactor.transform.position;

    public InteractManager(GameObject interactor, Camera camera, LayerMask layerMask)
    {
        _interactor = interactor;
        _camera = camera;
        _interactableLayerMask = layerMask;
    }

    public void Dispose()
    {
        if (_interactableItemTarget != null)
        {
            _interactableItemTarget.Deselect();
        }
    }

    public void DoUpdate()
    {
        _screenCenter.x = Screen.width * 0.5f;
        _screenCenter.y = Screen.height * 0.5f;

        _ray = _camera.ScreenPointToRay(_screenCenter);
    }

    public void MoveGrabTarget()
    {
        var targetPosition = _ray.GetPoint(_cachedInteractDistance);
        _pickableItemTarget.MoveTowards(targetPosition);
    }

    public void TryInteract()
    {
        if (_interactableItemTarget != null)
        {
            _interactableItemTarget.Interact(this);

            OnInteracted.SafeInvoke(_interactableItemTarget);
        }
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

    public void TryDrop()
    {
        if (_isGrabbing)
        {
            _isGrabbing = false;
        }

        if (!_isGrabbing && _pickableItemTarget != null)
        {
            _pickableItemTarget.EndGrab();

            OnGrabEnd.SafeInvoke();
        }
    }

    public bool IsGrabAvailable()
    {
        _pickableItemTarget = null;

        if (!IsInteractAvailable())
        {
            return false;
        }

        if (!_interactableItemTarget.TryGetComponent<PickableItemView>(out var pickableItem))
        {
            return false;
        }

        _pickableItemTarget = pickableItem;

        return true;
    }

    public bool IsGrabbing()
    {
        return _isGrabbing;
    }

    public bool IsInteractAvailable()
    {
        return _interactableItemTarget != null;
    }

    public void FindNewTarget()
    {
        _cachedInteractDistance = 0;

        var raycast = Physics.Raycast(_ray, out var hit, _interactDistance, _interactableLayerMask);
        
        if (raycast)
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
            else
            {
                DelectIfTargetLost();
            }
        }
        else
        {
            DelectIfTargetLost();
        }

        var interactAvailableCurrentFrame = _interactableItemTarget != null;

        if (interactAvailableCurrentFrame != _interactAvailableLastFrame)
        {
            _interactAvailableLastFrame = interactAvailableCurrentFrame;
            OnInteractAvailable.SafeInvoke(interactAvailableCurrentFrame);

            OnGrabAvailable.SafeInvoke(IsGrabAvailable());
        }

#if UNITY_EDITOR
        var color = raycast ? Color.green : Color.red;
        var start = _ray.origin;
        var end = _ray.origin + _ray.direction * _interactDistance;
        Debug.DrawLine(start, end, color);
#endif
    }

    private void DelectIfTargetLost()
    {
        if (_interactableItemTarget != null)
        {
            _interactableItemTarget.Deselect();
            _interactableItemTarget = null;
        }
    }
}

using System;
using Game.Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;

public sealed class MobileControlsView : BaseHud
{
    public event Action OnPauseButtonClicked;
    public event Action OnPickupButtonClicked;
    public event Action OnItemListButtonClicked;
    
    [SerializeField]
    private Button _btnPickup;

    [SerializeField]
    private Button _btnPause;

    [SerializeField]
    private Button _btnItemList;

    [SerializeField]
    public JoystickView MoveJoystick;

    [SerializeField]
    public InvisibleJoystickView InvisibleJoystick;

    protected override void OnEnable()
    {
        _btnPickup.onClick.AddListener(ButtonPickupClickHandler);
        _btnPause.onClick.AddListener(ButtonPauseClickHandler);
        _btnItemList.onClick.AddListener(ButtonItemListClickHandler);
    }

    protected override void OnDisable()
    {
        _btnPickup.onClick.RemoveListener(ButtonPickupClickHandler);
        _btnPause.onClick.RemoveListener(ButtonPauseClickHandler);
        _btnItemList.onClick.RemoveListener(ButtonItemListClickHandler);
    }

    private void ButtonPauseClickHandler()
    {
        OnPauseButtonClicked.SafeInvoke();
    }

    private void ButtonPickupClickHandler()
    {
        OnPickupButtonClicked.SafeInvoke();
    }

    private void ButtonItemListClickHandler()
    {
        OnItemListButtonClicked.SafeInvoke();
    }
}

public sealed class MobileControlsMediator : Mediator<MobileControlsView>
{
    [Inject] private InputManager _inputManager;
    [Inject] private Timer _timer;
    [Inject] private HudManager _hudManager;
    [Inject] private PickupManager _pickupManager;

    private Vector2 _input;
    private Vector2 _mouse;

    protected override void Show()
    {
        _view.OnPickupButtonClicked += View_OnPickupClicked;
        _view.OnPauseButtonClicked += View_OnPauseClicked;
        _view.OnItemListButtonClicked += View_OnItemListButtonClicked;
        _timer.TICK += Timer_TICK;
    }

    protected override void Hide()
    {
        _view.OnPickupButtonClicked -= View_OnPickupClicked;
        _view.OnPauseButtonClicked -= View_OnPauseClicked;
        _view.OnItemListButtonClicked -= View_OnItemListButtonClicked;
        _timer.TICK -= Timer_TICK;
    }

    private void View_OnPauseClicked()
    {

    }

    private void View_OnPickupClicked()
    {
        _pickupManager.TryPickup();
    }

    private void View_OnItemListButtonClicked()
    {
        if (_hudManager.IsShowed<ShoppingListMediator>())
        {
            _hudManager.HideAdditional<ShoppingListMediator>();
        }
        else
        {
            _hudManager.ShowAdditional<ShoppingListMediator>();
        }
    }

    private void Timer_TICK()
    {
        _input.x = _view.MoveJoystick.Horizontal;
        _input.y = _view.MoveJoystick.Vertical;

        _mouse.x = _view.InvisibleJoystick.Horizontal;
        _mouse.y = _view.InvisibleJoystick.Vertical;

        _inputManager.SetJoystickValues(_input, _mouse);
    }
}

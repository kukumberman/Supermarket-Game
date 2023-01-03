using System;
using Core;
using Game.Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;

public sealed class MobileControlsViewModel : Observable
{
    public bool IsPickupAvailable;
    public bool IsGrabStateActive;
}

public sealed class MobileControlsView : BaseHudWithModel<MobileControlsViewModel>
{
    public event Action OnPauseButtonClicked;
    public event Action OnPickupButtonClicked;
    public event Action OnGrabButtonClicked;
    public event Action OnJumpButtonClicked;
    public event Action OnItemListButtonClicked;
    
    [SerializeField]
    private Button _btnPickup;

    [SerializeField]
    private Button _btnGrab;

    [SerializeField]
    private Button _btnJump;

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
        _btnGrab.onClick.AddListener(ButtonGrabClickHandler);
        _btnJump.onClick.AddListener(ButtonJumpClickedHandler);
        _btnPause.onClick.AddListener(ButtonPauseClickHandler);
        _btnItemList.onClick.AddListener(ButtonItemListClickHandler);
    }

    protected override void OnDisable()
    {
        _btnPickup.onClick.RemoveListener(ButtonPickupClickHandler);
        _btnGrab.onClick.RemoveListener(ButtonGrabClickHandler);
        _btnJump.onClick.RemoveListener(ButtonJumpClickedHandler);
        _btnPause.onClick.RemoveListener(ButtonPauseClickHandler);
        _btnItemList.onClick.RemoveListener(ButtonItemListClickHandler);
    }

    protected override void OnModelChanged(MobileControlsViewModel model)
    {
        var active = model.IsPickupAvailable;

        _btnPickup.interactable = active;
        _btnGrab.interactable = active;

        //test
        var grabTxt = _btnGrab.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        grabTxt.text = model.IsGrabStateActive ? "Drop" : "Grab";
    }

    private void ButtonPauseClickHandler()
    {
        OnPauseButtonClicked.SafeInvoke();
    }

    private void ButtonPickupClickHandler()
    {
        OnPickupButtonClicked.SafeInvoke();
    }

    private void ButtonGrabClickHandler()
    {
        OnGrabButtonClicked.SafeInvoke();
    }

    private void ButtonJumpClickedHandler()
    {
        OnJumpButtonClicked.SafeInvoke();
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
    [Inject] private IPlayerController _player;

    private Vector2 _input;
    private Vector2 _mouse;

    private MobileControlsViewModel _viewModel;

    protected override void Show()
    {
        _viewModel = new MobileControlsViewModel()
        {
            IsPickupAvailable = _pickupManager.IsPickupAvailable(),
        };

        _view.Model = _viewModel;

        _view.OnPickupButtonClicked += View_OnPickupClicked;
        _view.OnGrabButtonClicked += View_OnGrabButtonClicked;
        _view.OnJumpButtonClicked += View_OnJumpButtonClicked;
        _view.OnPauseButtonClicked += View_OnPauseClicked;
        _view.OnItemListButtonClicked += View_OnItemListButtonClicked;
        _timer.TICK += Timer_TICK;

        _pickupManager.OnPickupStateChanged += PickupManager_OnPickupStateChanged;
        _pickupManager.OnGrabStateChanged += PickupManager_OnGrabStateChanged;
    }

    protected override void Hide()
    {
        _view.OnPickupButtonClicked -= View_OnPickupClicked;
        _view.OnGrabButtonClicked -= View_OnGrabButtonClicked;
        _view.OnJumpButtonClicked -= View_OnJumpButtonClicked;
        _view.OnPauseButtonClicked -= View_OnPauseClicked;
        _view.OnItemListButtonClicked -= View_OnItemListButtonClicked;
        _timer.TICK -= Timer_TICK;

        _pickupManager.OnPickupStateChanged -= PickupManager_OnPickupStateChanged;
        _pickupManager.OnGrabStateChanged -= PickupManager_OnGrabStateChanged;
    }

    private void PickupManager_OnPickupStateChanged(bool isPickupAvailable)
    {
        _viewModel.IsPickupAvailable = isPickupAvailable;
        _viewModel.SetChanged();
    }

    private void PickupManager_OnGrabStateChanged(bool isGrabStateActive)
    {
        _viewModel.IsGrabStateActive = isGrabStateActive;
        _viewModel.SetChanged();
    }

    private void View_OnPauseClicked()
    {

    }

    private void View_OnPickupClicked()
    {
        _pickupManager.TryPickup();
    }

    private void View_OnGrabButtonClicked()
    {
        _pickupManager.TryGrab();
    }

    private void View_OnJumpButtonClicked()
    {
        _player.JumpInput(true);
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

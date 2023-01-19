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
    public bool IsInteractAvailable;
    public bool IsGrabAvailable;
    public bool HasShoppingList;
}

public sealed class MobileControlsView : BaseHudWithModel<MobileControlsViewModel>
{
    public event Action OnPauseButtonClicked;
    public event Action OnInteractButtonClicked;
    public event Action OnGrabButtonClicked;
    public event Action OnJumpButtonClicked;
    public event Action OnItemListButtonClicked;
    
    [SerializeField]
    private Button _btnInteract;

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
        _btnInteract.onClick.AddListener(ButtonInteractClickHandler);
        _btnGrab.onClick.AddListener(ButtonGrabClickHandler);
        _btnJump.onClick.AddListener(ButtonJumpClickedHandler);
        _btnPause.onClick.AddListener(ButtonPauseClickHandler);
        _btnItemList.onClick.AddListener(ButtonItemListClickHandler);
    }

    protected override void OnDisable()
    {
        _btnInteract.onClick.RemoveListener(ButtonInteractClickHandler);
        _btnGrab.onClick.RemoveListener(ButtonGrabClickHandler);
        _btnJump.onClick.RemoveListener(ButtonJumpClickedHandler);
        _btnPause.onClick.RemoveListener(ButtonPauseClickHandler);
        _btnItemList.onClick.RemoveListener(ButtonItemListClickHandler);
    }

    protected override void OnModelChanged(MobileControlsViewModel model)
    {
        _btnInteract.interactable = model.IsInteractAvailable;
        _btnGrab.interactable = model.IsGrabAvailable;
        _btnItemList.gameObject.SetActive(model.HasShoppingList);
        
        //test
        //var grabTxt = _btnGrab.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        //grabTxt.text = model.IsGrabStateActive ? "Drop" : "Grab";
    }

    private void ButtonPauseClickHandler()
    {
        OnPauseButtonClicked.SafeInvoke();
    }

    private void ButtonInteractClickHandler()
    {
        OnInteractButtonClicked.SafeInvoke();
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
    [Inject] private InteractManager _interactManager;
    [Inject] private MobileControlsManager _mobileControlsManager;
    [Inject] private GameMode _currentGameMode;

    private Vector2 _input;
    private Vector2 _mouse;

    private MobileControlsViewModel _viewModel;

    protected override void Show()
    {
        _viewModel = new MobileControlsViewModel()
        {
            IsInteractAvailable = _interactManager.IsInteractAvailable(),
            IsGrabAvailable = _interactManager.IsGrabAvailable(),
            HasShoppingList = _currentGameMode.GetType() == typeof(HurryUpGameMode),
        };

        _view.Model = _viewModel;

        _view.OnInteractButtonClicked += View_OnInteractClicked;
        _view.OnGrabButtonClicked += View_OnGrabButtonClicked;
        _view.OnJumpButtonClicked += View_OnJumpButtonClicked;
        _view.OnPauseButtonClicked += View_OnPauseClicked;
        _view.OnItemListButtonClicked += View_OnItemListButtonClicked;
        _timer.TICK += Timer_TICK;

        _interactManager.OnGrabAvailable += PickupManager_OnGrabAvailable;
        _interactManager.OnGrabBegin += PickupManager_OnGrabBegin;
        _interactManager.OnGrabEnd += PickupManager_OnGrabEnd;
        _interactManager.OnInteractAvailable += InteractManager_OnInteractAvailable;
    }

    protected override void Hide()
    {
        _view.OnInteractButtonClicked -= View_OnInteractClicked;
        _view.OnGrabButtonClicked -= View_OnGrabButtonClicked;
        _view.OnJumpButtonClicked -= View_OnJumpButtonClicked;
        _view.OnPauseButtonClicked -= View_OnPauseClicked;
        _view.OnItemListButtonClicked -= View_OnItemListButtonClicked;
        _timer.TICK -= Timer_TICK;

        _interactManager.OnGrabAvailable -= PickupManager_OnGrabAvailable;
        _interactManager.OnGrabBegin -= PickupManager_OnGrabBegin;
        _interactManager.OnGrabEnd -= PickupManager_OnGrabEnd;
        _interactManager.OnInteractAvailable -= InteractManager_OnInteractAvailable;
    }

    private void InteractManager_OnInteractAvailable(bool available)
    {
        _viewModel.IsInteractAvailable = available;
        _viewModel.SetChanged();
    }

    private void PickupManager_OnGrabAvailable(bool available)
    {
        _viewModel.IsGrabAvailable = available;
        _viewModel.SetChanged();
    }

    private void PickupManager_OnGrabBegin()
    {
        _viewModel.IsInteractAvailable = false;
        _viewModel.SetChanged();
    }

    private void PickupManager_OnGrabEnd()
    {
        _viewModel.IsInteractAvailable = _interactManager.IsInteractAvailable();
        _viewModel.SetChanged();
    }

    private void View_OnPauseClicked()
    {
        _hudManager.ShowAdditional<PauseViewMediator>();
    }

    private void View_OnInteractClicked()
    {
        _mobileControlsManager.DispatchClickAction(MobileButtonActionType.Interact);
    }

    private void View_OnGrabButtonClicked()
    {
        _mobileControlsManager.DispatchClickAction(MobileButtonActionType.Grab);
    }

    private void View_OnJumpButtonClicked()
    {
        _mobileControlsManager.DispatchClickAction(MobileButtonActionType.Jump);
    }

    private void View_OnItemListButtonClicked()
    {
        _mobileControlsManager.DispatchClickAction(MobileButtonActionType.ShoppingList);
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

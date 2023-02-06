using System;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Game.States;
using Injection;
using UnityEngine;
using UnityEngine.UI;

public sealed class PauseView : BaseHud
{
    public event Action OnContinueClicked;
    public event Action OnSettingsClicked;
    public event Action OnMenuClicked;

    [SerializeField] private Button _btnContinue;
    [SerializeField] private Button _btnSettings;
    [SerializeField] private Button _btnMenu;

    protected override void OnEnable()
    {
        _btnContinue.onClick.AddListener(ButtonContinueClickHandler);
        _btnSettings.onClick.AddListener(ButtonSettingsClickHandler);
        _btnMenu.onClick.AddListener(ButtonMenuClickHandler);
    }

    protected override void OnDisable()
    {
        _btnContinue.onClick.RemoveListener(ButtonContinueClickHandler);
        _btnSettings.onClick.RemoveListener(ButtonSettingsClickHandler);
        _btnMenu.onClick.RemoveListener(ButtonMenuClickHandler);
    }

    private void ButtonContinueClickHandler()
    {
        OnContinueClicked.SafeInvoke();
    }

    private void ButtonSettingsClickHandler()
    {
        OnSettingsClicked.SafeInvoke();
    }

    private void ButtonMenuClickHandler()
    {
        OnMenuClicked.SafeInvoke();
    }
}

public sealed class PauseViewMediator : Mediator<PauseView>
{
    [Inject] private PauseManager _pauseManager;
    [Inject] private InputManager _inputManager;
    [Inject] private HudManager _hudManager;
    [Inject] private GameStateManager _gameStateManager;

    private bool _inputEnabledBefore;
    private bool _mouseVisibleBefore;

    public override bool CanPop()
    {
        return true;
    }

    protected override void Show()
    {
        _view.OnMenuClicked += View_OnMenuClicked;
        _view.OnSettingsClicked += View_OnSettingsClicked;
        _view.OnContinueClicked += View_OnContinueClicked;
        
        _pauseManager.IsPaused = true;

        _inputEnabledBefore = _inputManager.InputEnabled;
        _mouseVisibleBefore = _inputManager.MouseVisible;

        _inputManager.InputEnabled = false;

        if (_inputManager.CurrentInputType == InputType.Keyboard)
        {
            _inputManager.MouseVisible = true;
        }
    }

    protected override void Hide()
    {
        _view.OnMenuClicked -= View_OnMenuClicked;
        _view.OnSettingsClicked -= View_OnSettingsClicked;
        _view.OnContinueClicked -= View_OnContinueClicked;

        _pauseManager.IsPaused = false;

        _inputManager.InputEnabled = _inputEnabledBefore;

        if (_inputManager.CurrentInputType == InputType.Keyboard)
        {
            _inputManager.MouseVisible = _mouseVisibleBefore;
        }
    }

    private void View_OnContinueClicked()
    {
        HideSelf();
    }

    private void View_OnSettingsClicked()
    {
        _hudManager.ShowAdditional<SettingsViewMediator>();
    }

    private void View_OnMenuClicked()
    {
        HideSelf();

        _inputManager.MouseVisible = true;

        _gameStateManager.SwitchToState(new MainMenuState());
    }

    private void HideSelf()
    {
        _hudManager.HideAdditional<PauseViewMediator>();
    }
}

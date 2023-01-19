using System;
using Game.Core.UI;
using Game.Managers;
using Game.States;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;

public sealed class MainMenuView : BaseHud
{
    public event Action OnPlayEndlessClicked;
    public event Action OnPlayHurryUpClicked;
    public event Action OnSettingsClicked;

    [SerializeField] private Button _btnPlayEndless;
    [SerializeField] private Button _btnPlayHurryUp;
    [SerializeField] private Button _btnSettings;
    [SerializeField] private Button _btnShutdown;

    protected override void OnEnable()
    {
        _btnPlayEndless.onClick.AddListener(ButtonPlayEndlessClickHandler);
        _btnPlayHurryUp.onClick.AddListener(ButtonPlayHurryUpClickHandler);
        _btnSettings.onClick.AddListener(ButtonSettingsClickHandler);
        _btnShutdown.onClick.AddListener(ButtonShutdownClickHandler);
    }

    protected override void OnDisable()
    {
        _btnPlayEndless.onClick.RemoveListener(ButtonPlayEndlessClickHandler);
        _btnPlayHurryUp.onClick.RemoveListener(ButtonPlayHurryUpClickHandler);
        _btnSettings.onClick.RemoveListener(ButtonSettingsClickHandler);
        _btnShutdown.onClick.RemoveListener(ButtonShutdownClickHandler);
    }

    private void ButtonPlayEndlessClickHandler()
    {
        OnPlayEndlessClicked.SafeInvoke();
    }

    private void ButtonPlayHurryUpClickHandler()
    {
        OnPlayHurryUpClicked.SafeInvoke();
    }

    private void ButtonSettingsClickHandler()
    {
        OnSettingsClicked.SafeInvoke();
    }

    private void ButtonShutdownClickHandler()
    {
        Application.Quit();
    }
}

public sealed class MainMenuViewMediator : Mediator<MainMenuView>
{
    [Inject] private GameStateManager _gameStateManager;
    [Inject] private HudManager _hudManager;

    protected override void Show()
    {
        _view.OnPlayEndlessClicked += View_OnPlayEndlessClicked;
        _view.OnPlayHurryUpClicked += View_OnPlayHurryUpCliced;
        _view.OnSettingsClicked += View_OnSettingsClicked;
    }

    protected override void Hide()
    {
        _view.OnPlayEndlessClicked -= View_OnPlayEndlessClicked;
        _view.OnPlayHurryUpClicked -= View_OnPlayHurryUpCliced;
        _view.OnSettingsClicked -= View_OnSettingsClicked;
    }

    private void View_OnPlayHurryUpCliced()
    {
        _gameStateManager.SwitchToState(new GameplayState(GameModeType.HurryUp));
    }

    private void View_OnPlayEndlessClicked()
    {
        _gameStateManager.SwitchToState(new GameplayState(GameModeType.Endless));
    }

    private void View_OnSettingsClicked()
    {
        _hudManager.ShowAdditional<SettingsViewMediator>();
    }
}

using System;
using Core;
using Game.Core.UI;
using Game.States;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class HurryUpEndViewModel : Observable
{
    public int SuccessCount;
}

public sealed class HurryUpEndView : BaseHudWithModel<HurryUpEndViewModel>
{
    public event Action OnRestartClicked;
    public event Action OnMenuClicked;

    [SerializeField] private Text _txtCount;
    [SerializeField] private Button _btnRestart;
    [SerializeField] private Button _btnMenu;

    protected override void OnEnable()
    {
        _btnRestart.onClick.AddListener(ButtonRestartClickHandler);
        _btnMenu.onClick.AddListener(ButtonMenuClickHandler);
    }

    protected override void OnDisable()
    {
        _btnRestart.onClick.RemoveListener(ButtonRestartClickHandler);
        _btnMenu.onClick.RemoveListener(ButtonMenuClickHandler);
    }

    protected override void OnModelChanged(HurryUpEndViewModel model)
    {
        _txtCount.text = $"{model.SuccessCount}";
    }

    private void ButtonRestartClickHandler()
    {
        OnRestartClicked.SafeInvoke();
    }

    private void ButtonMenuClickHandler()
    {
        OnMenuClicked.SafeInvoke();
    }
}

public sealed class HurryUpEndViewMediator : Mediator<HurryUpEndView>
{
    [Inject] private InputManager _inputManager;
    [Inject] private GameStateManager _gameStateManager;

    private readonly int _successCount;

    public HurryUpEndViewMediator(int successCount)
    {
        _successCount = successCount;
    }

    protected override void Show()
    {
        _view.OnRestartClicked += View_OnRestartClicked;
        _view.OnMenuClicked += View_OnMenuClicked;
        
        _inputManager.InputEnabled = false;

        if (_inputManager.CurrentInputType == InputType.Keyboard)
        {
            _inputManager.MouseVisible = true;
        }

        _view.Model = new HurryUpEndViewModel
        {
            SuccessCount = _successCount
        };
    }

    protected override void Hide()
    {
        _view.OnRestartClicked -= View_OnRestartClicked;
        _view.OnMenuClicked -= View_OnMenuClicked;
    }

    private void View_OnMenuClicked()
    {
        _gameStateManager.SwitchToState(new MainMenuState());
    }

    private void View_OnRestartClicked()
    {
        _gameStateManager.SwitchToState(new GameplayState(GameModeType.HurryUp));
    }
}

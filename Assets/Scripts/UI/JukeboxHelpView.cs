using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class JukeboxHelpViewModel : Observable
{
    public string MusicDirectoryPath;
}

public sealed class JukeboxHelpView : BaseHudWithModel<JukeboxHelpViewModel>
{
    public event Action OnCloseClicked;

    [SerializeField] private Button _btnClose;
    [SerializeField] private Text _txtDirectory;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHanler);
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHanler);
    }

    private void ButtonCloseClickHanler()
    {
        OnCloseClicked.SafeInvoke();
    }

    protected override void OnModelChanged(JukeboxHelpViewModel model)
    {
        _txtDirectory.text = model.MusicDirectoryPath;
    }
}

public sealed class JukeboxHelpViewMediator : Mediator<JukeboxHelpView>
{
    [Inject] private InputManager _inputManager;
    [Inject] private HudManager _hudManager;
    [Inject] private AudioManager _audioManager;

    public override bool CanPop()
    {
        return true;
    }

    protected override void Show()
    {
        _inputManager.InputEnabled = false;

        if (_inputManager.CurrentInputType == InputType.Keyboard)
        {
            _inputManager.MouseVisible = true;
        }

        _view.OnCloseClicked += View_OnCloseClicked;

        _view.Model = new JukeboxHelpViewModel
        {
            MusicDirectoryPath = _audioManager.GetMusicDirectoryPath(),
        };
    }

    protected override void Hide()
    {
        _view.OnCloseClicked -= View_OnCloseClicked;

        _inputManager.InputEnabled = true;

        if (_inputManager.CurrentInputType == InputType.Keyboard)
        {
            _inputManager.MouseVisible = false;
        }
    }

    private void View_OnCloseClicked()
    {
        _hudManager.HideAdditional<JukeboxHelpViewMediator>();
    }
}

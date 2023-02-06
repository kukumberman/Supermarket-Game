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
    public bool IsUserMusicAllowed;
    public string MusicDirectoryPath;
}

public sealed class JukeboxHelpView : BaseHudWithModel<JukeboxHelpViewModel>
{
    public event Action OnCloseClicked;

    [SerializeField] private Button _btnClose;
    [SerializeField] private Button _btnOpenExplorer;
    [SerializeField] private Text _txtDirectory;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHanler);
        _btnOpenExplorer.onClick.AddListener(ButtonOpenExplorerClickHandler);
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHanler);
        _btnOpenExplorer.onClick.RemoveListener(ButtonOpenExplorerClickHandler);
    }

    private void ButtonCloseClickHanler()
    {
        OnCloseClicked.SafeInvoke();
    }

    protected override void OnModelChanged(JukeboxHelpViewModel model)
    {
        _btnOpenExplorer.gameObject.SetActive(model.IsUserMusicAllowed);

        if (model.IsUserMusicAllowed)
        {
            var fmt = "You can add custom music to play it in the game!\nNavigate this path:\n{0}";
            _txtDirectory.text = string.Format(fmt, model.MusicDirectoryPath);
        }
        else
        {
            var fmt = "You can add custom music to play it in the game!\nUnfortunately, this feature is unsupported on current platform ({0})";
            _txtDirectory.text = string.Format(fmt, Application.platform);
        }
    }

    private void ButtonOpenExplorerClickHandler()
    {
        var url = "file://" + Model.MusicDirectoryPath;
        Application.OpenURL(url);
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
            IsUserMusicAllowed = _audioManager.IsCurrentPlatformSupportsUserMusic(),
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

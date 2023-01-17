using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using Text = TMPro.TextMeshProUGUI;

public sealed class HurryUpEndViewModel : Observable
{
    public int SuccessCount;
}

public sealed class HurryUpEndView : BaseHudWithModel<HurryUpEndViewModel>
{
    [SerializeField] private Text _txtCount;

    protected override void OnEnable()
    {

    }

    protected override void OnDisable()
    {

    }

    protected override void OnModelChanged(HurryUpEndViewModel model)
    {
        _txtCount.text = $"{model.SuccessCount}";
    }
}

public sealed class HurryUpEndViewMediator : Mediator<HurryUpEndView>
{
    [Inject] private InputManager _inputManager;

    private readonly int _successCount;

    public HurryUpEndViewMediator(int successCount)
    {
        _successCount = successCount;
    }

    protected override void Show()
    {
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

    }
}

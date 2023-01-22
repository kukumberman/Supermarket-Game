using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using Text = TMPro.TextMeshProUGUI;

public sealed class HurryUpViewModel : Observable
{
    public int SecondsLeft;
}

public sealed class HurryUpView : BaseHudWithModel<HurryUpViewModel>
{
    [SerializeField] private Text _txtTime;

    [SerializeField] private Transform _arrowPointer;

    protected override void OnEnable()
    {

    }

    protected override void OnDisable()
    {

    }

    protected override void OnModelChanged(HurryUpViewModel model)
    {
        UpdateTime();
        UpdateArrow();
    }

    private void UpdateTime()
    {
        _txtTime.text = FormatSeconds(Model.SecondsLeft);
    }

    private void UpdateArrow()
    {
        const int degreesPerSecond = 360 / 60;

        float angle = Model.SecondsLeft * degreesPerSecond;
        _arrowPointer.localRotation = Quaternion.AngleAxis(-angle, Vector3.forward);
    }

    private static string FormatSeconds(int seconds)
    {
        var timeSpan = System.TimeSpan.FromSeconds(seconds);
        return timeSpan.ToString("mm\\:ss");
    }
}

public sealed class HurryUpViewMediator : Mediator<HurryUpView>
{
    [Inject] private HurryUpManager _hurryUpManager;

    private HurryUpViewModel _viewModel;

    protected override void Show()
    {
        _hurryUpManager.OnTimeStart += HurryUpManager_OnTimeStart;
        _hurryUpManager.OnTick += HurryUpManager_OnTick;

        _viewModel = new HurryUpViewModel
        {
            SecondsLeft = _hurryUpManager.SecondsLeft
        };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _hurryUpManager.OnTimeStart -= HurryUpManager_OnTimeStart;
        _hurryUpManager.OnTick -= HurryUpManager_OnTick;
    }

    private void HurryUpManager_OnTimeStart()
    {
        UpdateModel();
    }

    private void HurryUpManager_OnTick()
    {
        UpdateModel();
    }

    private void UpdateModel()
    {
        _viewModel.SecondsLeft = _hurryUpManager.SecondsLeft;
        _viewModel.SetChanged();
    }
}

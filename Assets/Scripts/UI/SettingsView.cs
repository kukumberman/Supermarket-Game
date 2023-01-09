using System;
using Core;
using Game.Config;
using Game.Core;
using Game.Core.UI;
using Game.Domain;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class SettingsModel : Observable
{
    public readonly UserSettings UserSettings;

    public ConfigSettings CfgSettings;

    //public bool MusicEnabled;
    //public float MusicVolume;
    //public bool SoundEnabled;
    //public float SoundVolume;
    //public float Fov;
    //public float LookSensitivity;
    //public bool Advanced;

    public SettingsModel(UserSettings settings)
    {
        UserSettings = settings;
    }
}

public sealed class SettingsView : BaseHudWithModel<SettingsModel>
{
    private const float kAudioMinThreshold = 0.05f;

    public event Action OnCloseClicked;

    //public event Action OnMusicClicked;
    //public event Action<float> OnMusicVolumeChanged;
    //public event Action OnSoundClicked;
    //public event Action<float> OnSoundVolumeChanged;
    //public event Action<float> OnFovChanged;
    //public event Action<float> OnLookSensitivityChanged;
    //public event Action<bool> OnAdvancedToggleChanged;
    
    [SerializeField] private Button _btnClose;

    [SerializeField] private Button _btnMusic;
    [SerializeField] private Slider _sliderMusic;

    [SerializeField] private Button _btnSound;
    [SerializeField] private Slider _sliderSound;

    [SerializeField] private Slider _sliderFov;
    [SerializeField] private Text _txtFov;

    [SerializeField] private Slider _lookSensitivity;

    [SerializeField] private Toggle _toggleAdvanced;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHanler);

        _btnMusic.onClick.AddListener(ButtonMusicClickHandler);
        _sliderMusic.onValueChanged.AddListener(SliderMusicChangeHandler);

        _btnSound.onClick.AddListener(ButtonSoundClickHandler);
        _sliderSound.onValueChanged.AddListener(SliderSoundChangeHandler);

        _sliderFov.onValueChanged.AddListener(SliderFovChangeHandler);
        _toggleAdvanced.onValueChanged.AddListener(ToggleAdvancedChangeHandler);

        _lookSensitivity.onValueChanged.AddListener(SliderLookSensitivityHandler);
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHanler);

        _btnMusic.onClick.RemoveListener(ButtonMusicClickHandler);
        _sliderMusic.onValueChanged.RemoveListener(SliderMusicChangeHandler);

        _btnSound.onClick.RemoveListener(ButtonSoundClickHandler);
        _sliderSound.onValueChanged.RemoveListener(SliderSoundChangeHandler);

        _sliderFov.onValueChanged.RemoveListener(SliderFovChangeHandler);
        _toggleAdvanced.onValueChanged.RemoveListener(ToggleAdvancedChangeHandler);

        _lookSensitivity.onValueChanged.RemoveListener(SliderLookSensitivityHandler);
    }

    protected override void OnApplyModel(SettingsModel model)
    {
        var settings = model.UserSettings;

        _sliderFov.maxValue = model.CfgSettings.FovMax;
        _sliderFov.value = settings.Fov;
        _sliderFov.minValue = model.CfgSettings.FovMin;

        _lookSensitivity.maxValue = model.CfgSettings.LookSensitivityMax;
        _lookSensitivity.value = settings.LookSensitivity;
        _lookSensitivity.minValue = model.CfgSettings.LookSensitivityMin;
    }

    protected override void OnModelChanged(SettingsModel model)
    {
        var settings = model.UserSettings;

        //test
        _btnMusic.GetComponentInChildren<Text>().color = settings.MusicEnabled ? Color.green : Color.red;
        _btnSound.GetComponentInChildren<Text>().color = settings.SoundEnabled ? Color.green : Color.red;

        _sliderMusic.SetValueWithoutNotify(settings.MusicEnabled ? settings.MusicVolume : 0);
        _sliderSound.SetValueWithoutNotify(settings.SoundEnabled ? settings.SoundVolume : 0);

        _txtFov.text = $"{settings.Fov}";
        _sliderFov.SetValueWithoutNotify(settings.Fov);

        _lookSensitivity.SetValueWithoutNotify(settings.LookSensitivity);

        _toggleAdvanced.SetIsOnWithoutNotify(settings.AdvancedDebug);
    }

    public void ButtonShutdownClickHandler()
    {
        Application.Quit();
    }

    private void ButtonCloseClickHanler()
    {
        OnCloseClicked.SafeInvoke();
    }

    private void ButtonMusicClickHandler()
    {
        Model.UserSettings.MusicEnabled = !Model.UserSettings.MusicEnabled;
        Model.SetChanged();

        //OnMusicClicked.SafeInvoke();
    }

    private void SliderMusicChangeHandler(float value)
    {
        Model.UserSettings.MusicVolume = value;
        Model.UserSettings.MusicEnabled = value > kAudioMinThreshold;
        Model.SetChanged();

        //OnMusicVolumeChanged.SafeInvoke(value);
    }

    private void ButtonSoundClickHandler()
    {
        Model.UserSettings.SoundEnabled = !Model.UserSettings.SoundEnabled;
        Model.SetChanged();

        //OnSoundClicked.SafeInvoke();
    }

    private void SliderSoundChangeHandler(float value)
    {
        Model.UserSettings.SoundVolume = value;
        Model.UserSettings.SoundEnabled = value > kAudioMinThreshold;
        Model.SetChanged();

        //OnSoundVolumeChanged.SafeInvoke(value);
    }

    private void SliderFovChangeHandler(float value)
    {
        var fov = Mathf.FloorToInt(value);

        if (Model.UserSettings.Fov == fov)
        {
            return;
        }

        Model.UserSettings.Fov = fov;
        Model.SetChanged();

        //OnFovChanged.SafeInvoke(value);
    }

    private void ToggleAdvancedChangeHandler(bool value)
    {
        Model.UserSettings.AdvancedDebug = value;
        Model.SetChanged();

        //OnAdvancedToggleChanged.SafeInvoke(value);
    }

    private void SliderLookSensitivityHandler(float value)
    {
        Model.UserSettings.LookSensitivity = value;
        Model.SetChanged();
    }
}

public sealed class SettingsViewMediator : Mediator<SettingsView>
{
    [Inject] private GameConfig _config;
    [Inject] private GameModel _gameModel;
    [Inject] private HudManager _hudManager;
    [Inject] private InputManager _inputManager;
    [Inject] private Timer _timer;
    [Inject] private UserSettingsController _userSettingsController;

    private SettingsModel _settingsModel;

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

        //_view.OnMusicClicked += View_OnMusicClicked;
        //_view.OnMusicVolumeChanged += View_OnMusicVolumeChanged;

        //_view.OnSoundClicked += View_OnSoundClicked;
        //_view.OnSoundVolumeChanged += View_OnSoundVolumeChanged;

        //_view.OnFovChanged += View_OnFovChanged;
        //_view.OnLookSensitivityChanged += View_OnLookSensitivityChanged;
        //_view.OnAdvancedToggleChanged += View_OnAdvancedToggleChanged;

        _settingsModel = new SettingsModel(_gameModel.Settings)
        {
            CfgSettings = _config.Settings
        };
        
        _view.Model = _settingsModel;

        _timer.ONE_SECOND_TICK += Timer_ONE_SECOND_TICK;
    }

    protected override void Hide()
    {
        _inputManager.InputEnabled = true;

        if (_inputManager.CurrentInputType == InputType.Keyboard)
        {
            _inputManager.MouseVisible = false;
        }

        ApplySettingsIfChanged();

        _timer.ONE_SECOND_TICK -= Timer_ONE_SECOND_TICK;

        _view.OnCloseClicked -= View_OnCloseClicked;

        //_view.OnMusicClicked -= View_OnMusicClicked;
        //_view.OnMusicVolumeChanged -= View_OnMusicVolumeChanged;

        //_view.OnSoundClicked -= View_OnSoundClicked;
        //_view.OnSoundVolumeChanged -= View_OnSoundVolumeChanged;

        //_view.OnFovChanged -= View_OnFovChanged;
        //_view.OnLookSensitivityChanged -= View_OnLookSensitivityChanged;
        //_view.OnAdvancedToggleChanged -= View_OnAdvancedToggleChanged;
    }

    private void ApplySettingsIfChanged()
    {
        if (_settingsModel.IsChanged)
        {
            //test
            Debug.Log("SettingsModel.Save");

            _settingsModel.Commit();

            _gameModel.Save();

            _userSettingsController.ApplyAll();
        }
    }

    private void Timer_ONE_SECOND_TICK()
    {
        ApplySettingsIfChanged();
    }

    private void View_OnCloseClicked()
    {
        _hudManager.HideAdditional<SettingsViewMediator>();
    }

    //private void View_OnMusicClicked()
    //{

    //}

    //private void View_OnMusicVolumeChanged(float value)
    //{

    //}

    //private void View_OnSoundClicked()
    //{

    //}

    //private void View_OnSoundVolumeChanged(float value)
    //{

    //}

    //private void View_OnFovChanged(float value)
    //{

    //}

    //private void View_OnLookSensitivityChanged(float value)
    //{

    //}

    //private void View_OnAdvancedToggleChanged(bool value)
    //{

    //}
}

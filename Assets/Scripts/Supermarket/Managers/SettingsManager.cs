using Injection;
using Supermarket;
using Supermarket.Level;
using UnityEngine;

public sealed class SettingsManager
{
    private const float kAudioMixerMutedValue = -80;
    private const float kAudioMixerDefaultValue = 0;

    private const string kAudioMusicVolumeName = "MusicVolume";
    private const string kAudioSoundVolumeName = "SoundVolume";

    [Inject] private LevelView _levelView;
    [Inject] private AudioManager _audioManager;
    [Inject] private SupermarketGameModel _gameModel;

    public void ApplyAll()
    {
        ApplyFov();
        ApplyAudio();
        ApplyAdvancedDebug();
    }

    public void ApplyFov()
    {
        var settings = _gameModel.Settings;

        var camera = _levelView.PlayerController.GetComponentInChildren<Cinemachine.CinemachineVirtualCamera>();
        camera.m_Lens.FieldOfView = settings.Fov;
    }

    public void ApplyAudio()
    {
        var settings = _gameModel.Settings;

        var mixer = _audioManager.AudioMixer;

        if (settings.MusicEnabled)
        {
            var volume = ConvertToAudioMixer(settings.MusicVolume);
            mixer.SetFloat(kAudioMusicVolumeName, volume);
        }
        else
        {
            mixer.SetFloat(kAudioMusicVolumeName, kAudioMixerMutedValue);
        }

        if (settings.SoundEnabled)
        {
            var volume = ConvertToAudioMixer(settings.SoundVolume);
            mixer.SetFloat(kAudioSoundVolumeName, volume);
        }
        else
        {
            mixer.SetFloat(kAudioSoundVolumeName, kAudioMixerMutedValue);
        }
    }

    public void ApplyAdvancedDebug()
    {
        var settings = _gameModel.Settings;

        var graphy = _levelView.GraphyPluginContainer;

        if (graphy.activeInHierarchy && !settings.AdvancedDebug)
        {
            graphy.SetActive(false);
        }

        if (!graphy.activeInHierarchy && settings.AdvancedDebug)
        {
            graphy.SetActive(true);
        }
    }

    private static float ConvertToAudioMixer(float value01)
    {
        return LogarithmicIsBetter(value01);
    }

    private static float LinearKindaWrong(float value01)
    {
        return Mathf.Lerp(kAudioMixerMutedValue, kAudioMixerDefaultValue, value01);
    }

    private static float LogarithmicIsBetter(float value01)
    {
        float value = Mathf.Clamp(value01, (float)1e-6, 1);
        return Mathf.Log10(value) * 20;
    }
}

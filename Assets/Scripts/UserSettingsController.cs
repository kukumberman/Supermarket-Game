using Game.Domain;
using Game.Level;
using Game.Managers;
using Injection;
using UnityEngine;

public sealed class UserSettingsController
{
    private const float kAudioMixerMutedValue = -80;
    private const float kAudioMixerDefaultValue = 0;

    private const string kAudioMusicVolumeName = "MusicVolume";
    private const string kAudioSoundVolumeName = "SoundVolume";

    [Inject] private HudManager _hudManager;
    [Inject] private LevelView _levelView;
    [Inject] private AudioManager _audioManager;
    [Inject] private GameModel _gameModel;

    public void ApplyAll()
    {
        ApplyFov();
        ApplyAudio();
        ApplyAdvancedDebug();
    }

    public void ApplyFov()
    {
        var camera = _levelView.PlayerController.GetComponentInChildren<Cinemachine.CinemachineVirtualCamera>();
        camera.m_Lens.FieldOfView = _gameModel.Settings.Fov;
    }

    public void ApplyAudio()
    {
        var settings = _gameModel.Settings;

        var mixer = _audioManager.AudioMixer;

        if (settings.MusicEnabled)
        {
            var volume = Mathf.Lerp(kAudioMixerMutedValue, kAudioMixerDefaultValue, settings.MusicVolume);
            mixer.SetFloat(kAudioMusicVolumeName, volume);
        }
        else
        {
            mixer.SetFloat(kAudioMusicVolumeName, kAudioMixerMutedValue);
        }

        if (settings.SoundEnabled)
        {
            var volume = Mathf.Lerp(kAudioMixerMutedValue, kAudioMixerDefaultValue, settings.SoundVolume);
            mixer.SetFloat(kAudioSoundVolumeName, volume);
        }
        else
        {
            mixer.SetFloat(kAudioSoundVolumeName, kAudioMixerMutedValue);
        }
    }

    public void ApplyAdvancedDebug()
    {

    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using Text = TMPro.TextMeshPro;

public sealed class JukeboxView : MonoBehaviour
{
    private const float kEndThreshold = 1e-1f;

    public event Action OnHelpClicked;

    [SerializeField]
    private bool _isEnabledAtStart;

    [SerializeField]
    private bool _autoPlayNext;

    [SerializeField]
    private Text _txtDisplay;

    [SerializeField]
    private Text _txtActive;

    [SerializeField]
    private GameObject _btnModeSwitch;

    [SerializeField]
    private AudioSource _audio;

    [SerializeField]
    private AudioClip[] _clips;

    private List<AudioClip> _userClips;

    private List<AudioClip> _activeClips;

    private int _currentIndex = 0;

    private int _playingTime;
    private int _playingTimeLastFrame;

    private bool _playUserAudio;

    private void Start()
    {
        _userClips = new List<AudioClip>();

        _activeClips = new List<AudioClip>();

        _activeClips.AddRange(_clips);

        _audio.clip = _activeClips[_currentIndex];

        if (_isEnabledAtStart)
        {
            _audio.Play();
        }

        UpdateVisual();
    }

    private void Update()
    {
        if (_autoPlayNext)
        {
            if (_audio.time >= _audio.clip.length - kEndThreshold)
            {
                Debug.Log("Setting next");
                SetNext();
            }
        }

        _playingTime = GetCurrentPlayingTime();

        if (_playingTime != _playingTimeLastFrame)
        {
            _playingTimeLastFrame = _playingTime;

            UpdateDisplay();
        }
    }

    public void AddUserClips(IEnumerable<AudioClip> clips)
    {
        _userClips.Clear();

        _userClips.AddRange(clips);

        UpdateVisual();
    }

    public void Dispose()
    {
        _audio.Stop();
    }

    public void DisplayHelp()
    {
        OnHelpClicked.SafeInvoke();
    }
    
    [ContextMenu(nameof(GoForwardToEnd))]
    private void GoForwardToEnd()
    {
        var offsetInSeconds = 3;
        var time = _audio.clip.length - offsetInSeconds;
        time = Mathf.Max(0, time);
        _audio.time = time;
    }

    [ContextMenu(nameof(SetNext))]
    public void SetNext()
    {
        SetInDirection(1);
        Play();
        UpdateVisual();
    }

    [ContextMenu(nameof(SetPrevious))]
    public void SetPrevious()
    {
        SetInDirection(-1);
        Play();
        UpdateVisual();
    }

    [ContextMenu(nameof(Toggle))]
    public void Toggle()
    {
        if (IsPlaying())
        {
            _audio.Pause();
        }
        else
        {
            _audio.Play();
        }

        UpdateActiveState();
    }

    public void SetInDirection(int direction)
    {
        var total = _activeClips.Count;

        var next = _currentIndex + direction;

        if (next >= total)
        {
            _currentIndex = 0;
        }
        else if (next < 0)
        {
            _currentIndex = total - 1;
        }
        else
        {
            _currentIndex += direction;
        }
    }

    public void SwitchMode()
    {
        _playUserAudio = !_playUserAudio;

        if (!HasUserClips())
        {
            _playUserAudio = false;
            return;
        }

        _currentIndex = 0;
        _activeClips.Clear();

        if (_playUserAudio)
        {
            _activeClips.AddRange(_userClips);
        }
        else
        {
            _activeClips.AddRange(_clips);
        }

        _audio.clip = _activeClips[_currentIndex];

        if (!_audio.isPlaying)
        {
            _audio.Play();
        }

        UpdateVisual();
    }

    private bool HasUserClips()
    {
        return _userClips.Count > 0;
    }

    private void Play()
    {
        _audio.Stop();
        _audio.time = 0;
        _audio.clip = _activeClips[_currentIndex];
        _audio.Play();
    }

    private void UpdateVisual()
    {
        UpdateDisplay();
        UpdateActiveState();

        _btnModeSwitch.SetActive(HasUserClips());
    }

    private void UpdateDisplay()
    {
        var selectedClip = _activeClips[_currentIndex];
        var name = selectedClip.name;

        var currentTime = GetCurrentPlayingTime();
        var maxTime = Mathf.FloorToInt(selectedClip.length);

        var current = _currentIndex + 1;
        var total = _activeClips.Count;

        var timeDisplay = $"{FormatSeconds(currentTime)} / {FormatSeconds(maxTime)}";
        var indexDisplay = $"{current}/{total}";

        _txtDisplay.text = $"{name}\n{timeDisplay}\n{indexDisplay}";
    }

    private void UpdateActiveState()
    {
        var active = IsPlaying();
        _txtActive.text = active ? "On" : "Off";
        _txtActive.color = active ? Color.green : Color.red;
    }

    private bool IsPlaying()
    {
        return _audio.isPlaying;
    }

    private int GetCurrentPlayingTime()
    {
        return Mathf.FloorToInt(_audio.time);
    }

    private static string FormatSeconds(int seconds)
    {
        var timeSpan = System.TimeSpan.FromSeconds(seconds);
        return timeSpan.ToString("mm\\:ss");
    }
}

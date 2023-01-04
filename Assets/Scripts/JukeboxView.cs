using UnityEngine;
using Text = TMPro.TextMeshPro;

public sealed class JukeboxView : MonoBehaviour
{
    [SerializeField]
    private bool _isEnabledAtStart;

    [SerializeField]
    private bool _autoPlayNext;

    [SerializeField]
    private Text _txtDisplay;

    [SerializeField]
    private Text _txtActive;

    [SerializeField]
    private AudioSource _audio;

    [SerializeField]
    private AudioClip[] _clips;

    private int _currentIndex = 0;

    private int _playingTime;
    private int _playingTimeLastFrame;

    private void Start()
    {
        _audio.clip = _clips[_currentIndex];

        if (_isEnabledAtStart)
        {
            Play();
        }

        UpdateVisual();
    }

    private void Update()
    {
        if (_autoPlayNext)
        {
            if (_audio.time >= _clips[_currentIndex].length)
            {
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
        var total = _clips.Length;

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

    private void Play()
    {
        _audio.clip = _clips[_currentIndex];
        _audio.Play();
    }

    private void UpdateVisual()
    {
        UpdateDisplay();
        UpdateActiveState();
    }

    private void UpdateDisplay()
    {
        var name = _clips[_currentIndex].name;

        var currentTime = GetCurrentPlayingTime();
        var maxTime = Mathf.FloorToInt(_clips[_currentIndex].length);

        var timeDisplay = $"{FormatSeconds(currentTime)} / {FormatSeconds(maxTime)}";
        var indexDisplay = $"{_currentIndex + 1}/{_clips.Length}";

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

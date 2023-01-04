using UnityEngine;
using Text = TMPro.TextMeshPro;

public sealed class JukeboxView : MonoBehaviour
{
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

    private void Start()
    {
        Play();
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
            _audio.Stop();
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
        var a = _currentIndex + 1;
        var b = _clips.Length;

        _txtDisplay.text = $"{name}\n{a}/{b}";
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
}

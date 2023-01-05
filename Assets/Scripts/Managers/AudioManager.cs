using UnityEngine;
using UnityEngine.Audio;

public sealed class AudioManager : MonoBehaviour
{
    [SerializeField]
    private AudioSource _background;

    [SerializeField]
    private AudioSource _bubblePop;

    [SerializeField]
    public AudioMixer AudioMixer;

    public void PlayBubblePop()
    {
        _bubblePop.Play();
    }

    public void PlayBackground()
    {
        var length = _background.clip.length;
        var startTime = Random.Range(length * 0.25f, length * 0.5f);
        _background.time = startTime;
        _background.loop = true;
        _background.Play();
    }
}

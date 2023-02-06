using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Networking;
using Random = UnityEngine.Random;

public sealed class AudioManager : MonoBehaviour
{
    public event Action OnUserMusicDownloaded;

    private readonly string[] _audioFileFilters = new[]
    {
        "*.mp3",
    };

    [SerializeField]
    private AudioSource _background;

    [SerializeField]
    private AudioSource _bubblePop;

    [SerializeField]
    public AudioMixer AudioMixer;

    private readonly List<string> _userMusicFiles = new List<string>();

    public readonly List<AudioClip> UserClips = new List<AudioClip>();

    public bool IsUserMusicDownloaded { get; private set; }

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

    public void StopBackground()
    {
        _background.Stop();
    }

    public string GetMusicDirectoryPath()
    {
        return Path.Combine(Application.persistentDataPath, "Music");
    }

    public async void LoadUserAudioClips()
    {
        //test - Task.WhenAll ?
        foreach (var file in _userMusicFiles)
        {
            var clip = await LoadAudioFileAsync(file).ConfigureAwait(true);
            UserClips.Add(clip);
        }

        IsUserMusicDownloaded = true;

        OnUserMusicDownloaded.SafeInvoke();
    }

    public void FindUserMusicFiles()
    {
        if (!IsCurrentPlatformSupportsUserMusic())
        {
            return;
        }
        
        var directory = GetMusicDirectoryPath();

        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
            return;
        }

        try
        {
            foreach (var filter in _audioFileFilters)
            {
                _userMusicFiles.AddRange(Directory.GetFiles(directory, filter));
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }

        for (int i = 0, length = _userMusicFiles.Count; i < length; i++)
        {
            _userMusicFiles[i] = "file://" + _userMusicFiles[i];
        }
    }

    public bool IsCurrentPlatformSupportsUserMusic()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            return false;
        }

        return true;
    }

    private static async Task<AudioClip> LoadAudioFileAsync(string path)
    {
        var request = UnityWebRequestMultimedia.GetAudioClip(path, AudioType.UNKNOWN);

        request.SendWebRequest();

        while (!request.isDone)
        {
            await Task.Yield();
        }

        var clip = DownloadHandlerAudioClip.GetContent(request);

        clip.name = Path.GetFileNameWithoutExtension(path);

        return clip;
    }
}

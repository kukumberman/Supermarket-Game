using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Networking;
using Random = UnityEngine.Random;

public sealed class AudioManager : MonoBehaviour
{
    [SerializeField]
    private AudioSource _background;

    [SerializeField]
    private AudioSource _bubblePop;

    [SerializeField]
    public AudioMixer AudioMixer;

    public readonly List<AudioClip> UserClips = new List<AudioClip>();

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

    public string GetMusicDirectoryPath()
    {
        return Path.Combine(Application.persistentDataPath, "Music");
    }

    public async Task LoadUserAudioClips()
    {
        var directory = GetMusicDirectoryPath();

        if (!Directory.Exists(directory))
        {
            return;
        }

        var files = Directory.GetFiles(directory, "*.mp3");

        for (int i = 0; i < files.Length; i++)
        {
            files[i] = "file://" + files[i];
        }

        foreach (var file in files)
        {
            var clip = await LoadAudioFileAsync(file).ConfigureAwait(true);
            UserClips.Add(clip);
        }
    }

    /*
    private static AudioClip CreateFromFilePath(string path)
    {
        var bytes = File.ReadAllBytes(path);
        var name = Path.GetFileNameWithoutExtension(path);
        var clip = CreateFromBytes(name, bytes);
        return clip;
    }

    private static AudioClip CreateFromBytes(string name, byte[] bytes)
    {
        var samples = new float[bytes.Length / 2];
        var rescaleFactor = 32767f;
        short st = 0;
        float ft = 0;

        for (int i = 0; i < samples.Length; i += 2)
        {
            st = BitConverter.ToInt16(bytes, i);
            ft = st / rescaleFactor;
            samples[i / 2] = ft;
        }

        var clip = AudioClip.Create(name, samples.Length, 1, 44100, false);
        clip.SetData(samples, 0);
        return clip;
    }
    */

    private async Task<AudioClip> LoadAudioFileAsync(string path)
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

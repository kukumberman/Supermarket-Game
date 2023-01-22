using System;
using System.IO;
using System.Collections;
using UnityEngine;

public sealed class ScreenshotMaker : MonoBehaviour
{
    [SerializeField]
    private Vector2Int _size;

    [SerializeField]
    private Camera _camera;

    [SerializeField]
    private KeyCode _key = KeyCode.Keypad5;

    [SerializeField]
    private Canvas[] _canvases;
    
    private RenderTexture _renderTexture;
    private Texture2D _screenshot;

    private void Start()
    {
        foreach (var canvas in _canvases)
        {
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = _camera;
            canvas.sortingOrder = 10;
            canvas.planeDistance = 0.25f;
        }

        _renderTexture = new RenderTexture(_size.x, _size.y, 24);
        _screenshot = new Texture2D(_renderTexture.width, _renderTexture.height);
    }

    private void OnDestroy()
    {
        _renderTexture.Release();
        Destroy(_renderTexture);
        Destroy(_screenshot);
    }

    private void Update()
    {
        if (Input.GetKeyDown(_key))
        {
            MakeScreenshot();
        }
    }

    private void MakeScreenshot()
    {
        _camera.targetTexture = _renderTexture;
        _camera.Render();

        RenderTexture.active = _renderTexture;
        Rect rect = new Rect(0, 0, _screenshot.width, _screenshot.height);
        _screenshot.ReadPixels(rect, 0, 0);
        _screenshot.Apply();

        RenderTexture.active = null;
        _camera.targetTexture = null;

        string fileName = DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + ".jpg";
        string path = Application.isEditor ? Application.dataPath : Application.persistentDataPath;
        string directory = Path.Combine(path, "Screenshots");
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string savePath = Path.Combine(directory, fileName);
        File.WriteAllBytes(savePath, _screenshot.EncodeToJPG());
    }
}

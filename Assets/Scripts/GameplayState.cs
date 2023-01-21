using Game.Core;
using Game.Level;
using Game.Managers;
using Game.States;
using Injection;
using UnityEngine;

public sealed class GameplayState : GameState
{
    [Inject] private Context _context;
    [Inject] private LevelView _levelView;
    [Inject] private InputManager _inputManager;
    [Inject] private Timer _timer;
    [Inject] private HudManager _hudManager;
    [Inject] private AudioManager _audioManager;

    private Vector2 _moveInput;
    private Vector2 _lookInput;

    private IPlayerController _player;
    private InteractManager _interactManager;
    private PauseManager _pauseManager;

    private GameMode _currentGameMode;

    private InputType[] _inputTypes = new InputType[] { InputType.Keyboard, InputType.Mobile };
    private int _currentInputTypeIndex;

    private JukeboxView[] _jukeboxes;

    private GameObject _itemsContainer;

    //test - jitter in fixed update, not sure why, use default update
    private bool _updateGrabInFixedUpdate = false;

    private readonly GameModeType _desiredGameMode;

    public GameplayState(GameModeType desiredMode)
    {
        _desiredGameMode = desiredMode;
    }

    public override void Initialize()
    {
        _inputManager.OnInputTypeChanged += InputManager_OnInputTypeChanged;

        _player = _levelView.PlayerController.GetComponent<IPlayerController>();

        if (_player == null)
        {
            Debug.LogError("LevelView.PlayerController gameObject should have component that implements IPlayerController interface");
        }

        _interactManager = new InteractManager(_levelView.PlayerController, _player.Camera, _levelView.InteractableItemLayerMask);

        _currentGameMode = GetInitialGameMode(_desiredGameMode);
        _pauseManager = new PauseManager();

        _context.InstallByType(_player, typeof(IPlayerController));
        _context.Install(_interactManager);
        _context.Install(_pauseManager);
        _context.InstallByType(_currentGameMode, typeof(GameMode));
        _context.Install(new MobileControlsManager());
        _context.ApplyInstall();

        _audioManager.PlayBackground();

        _timer.TICK += Timer_TICK;
        _timer.FIXED_TICK += Timer_FIXED_TICK;

        _interactManager.OnInteracted += InteractManager_OnInteracted;

        _jukeboxes = Object.FindObjectsOfType<JukeboxView>();

        SubscribeToJukeboxes();

        _inputManager.SetInputType(GetDefaultInputType());
        _inputManager.InputEnabled = true;

        if (_inputManager.CurrentInputType == InputType.Keyboard)
        {
            _inputManager.MouseVisible = false;
        }

        _currentGameMode.Initialize();

        SpawnPlayer();
        SpawnEnvironment();

        _audioManager.OnUserMusicDownloaded += AudioManager_OnUserMusicDownloaded;
        if (_audioManager.IsUserMusicDownloaded)
        {
            AudioManager_OnUserMusicDownloaded();
        }
    }

    public override void Dispose()
    {
        _audioManager.StopBackground();
        _audioManager.OnUserMusicDownloaded -= AudioManager_OnUserMusicDownloaded;

        Object.Destroy(_itemsContainer);

        _currentGameMode.Dispose();

        UnsubscribeFromJukeboxes();

        _interactManager.OnInteracted -= InteractManager_OnInteracted;

        _inputManager.OnInputTypeChanged -= InputManager_OnInputTypeChanged;

        _timer.TICK -= Timer_TICK;
        _timer.FIXED_TICK -= Timer_FIXED_TICK;

        if (_hudManager.IsShowed<MobileControlsMediator>())
        {
            _hudManager.HideAdditional<MobileControlsMediator>();
        }
    }

    private void Timer_TICK()
    {
        _interactManager.DoUpdate();

        if (!_interactManager.IsGrabbing())
        {
            _interactManager.FindNewTarget();
        }

        if (!_updateGrabInFixedUpdate)
        {
            MoveTargetIfGrabbing();
        }

        if (Input.GetKeyDown(InputManager.ChangeInputKey))
        {
            _currentInputTypeIndex = (_currentInputTypeIndex + 1) % _inputTypes.Length;

            _inputManager.SetInputType(_inputTypes[_currentInputTypeIndex]);
        }

        if (_inputManager.CurrentInputType == InputType.Keyboard)
        {
            _inputManager.UpdateKeyboardAndMouseValues();

            HandleKeyboardInputs();
        }

        HandleMovement();

        //test - check on android
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            var removed = _hudManager.TryPop();
            if (!removed)
            {
                _hudManager.ShowAdditional<PauseViewMediator>();
            }
        }
    }

    private void Timer_FIXED_TICK()
    {
        if (_updateGrabInFixedUpdate)
        {
            MoveTargetIfGrabbing();
        }
    }

    private void InteractManager_OnInteracted(InteractableItemView interactableItem)
    {
        if (!interactableItem.TryGetComponent<PickableItemView>(out var pickableItem))
        {
            return;
        }

        pickableItem.gameObject.SetActive(false);

        _audioManager.PlayBubblePop();
    }

    private void InputManager_OnInputTypeChanged()
    {
        if (_inputManager.CurrentInputType == InputType.Mobile)
        {
            _hudManager.ShowAdditional<MobileControlsMediator>();
        }
        else
        {
            _hudManager.HideAdditional<MobileControlsMediator>();
        }
    }

    private void HandleMovement()
    {
        _moveInput.x = _inputManager.Horizontal();
        _moveInput.y = _inputManager.Vertical();
        _player.MoveInput(_moveInput);

        _lookInput.x = _inputManager.MouseX();
        _lookInput.y = _inputManager.MouseY();
        _player.LookInput(_lookInput);
    }

    private void HandleKeyboardInputs()
    {
        if (Input.GetKeyDown(InputManager.InteractKey) && !HasBlockingInputUI())
        {
            if (!_interactManager.IsGrabbing())
            {
                _interactManager.TryInteract();
            }
        }

        if (Input.GetKeyDown(InputManager.GrabItemKey) && !HasBlockingInputUI())
        {
            _interactManager.TryGrab();
        }

        if (Input.GetKeyDown(InputManager.JumpKey) && !HasBlockingInputUI())
        {
            _player.JumpInput(true);
        }
    }

    private void SubscribeToJukeboxes()
    {
        foreach (var item in _jukeboxes)
        {
            item.OnHelpClicked += Jukebox_OnHelpClicked;
        }
    }

    private void UnsubscribeFromJukeboxes()
    {
        foreach (var item in _jukeboxes)
        {
            item.OnHelpClicked -= Jukebox_OnHelpClicked;
            item.Dispose();
        }
    }

    private void Jukebox_OnHelpClicked()
    {
        ShowJukeboxHelp();
    }

    private void ShowJukeboxHelp()
    {
        _hudManager.ShowAdditional<JukeboxHelpViewMediator>();
    }

    private void AudioManager_OnUserMusicDownloaded()
    {
        foreach (var item in _jukeboxes)
        {
            item.AddUserClips(_audioManager.UserClips);
        }
    }

    private bool HasBlockingInputUI()
    {
        return _hudManager.IsShowed<PauseViewMediator>() || _hudManager.IsShowed<JukeboxHelpViewMediator>();
    }

    private InputType GetDefaultInputType()
    {
        if (Application.isEditor)
        {
            return _inputTypes[_currentInputTypeIndex];
        }

        if (Application.platform == RuntimePlatform.Android)
        {
            return InputType.Mobile;
        }
        
        return InputType.Keyboard;
    }

    private void MoveTargetIfGrabbing()
    {
        if (_interactManager.IsGrabbing())
        {
            _interactManager.MoveGrabTarget();
        }
    }

    private GameMode GetInitialGameMode(GameModeType modeType)
    {
        switch (modeType)
        {
            case GameModeType.HurryUp:
                return new HurryUpGameMode();
            case GameModeType.Endless:
                return new EndlessGameMode();
            default:
                Debug.LogWarning($"GameplayState - mode for [{modeType}] not implemented, used [EndlessGameMode] instead");
                return new EndlessGameMode();
        }
    }

    private void SpawnEnvironment()
    {
        var position = _levelView.ItemsContainerPrefab.transform.position;
        _itemsContainer = Object.Instantiate(_levelView.ItemsContainerPrefab, position, Quaternion.identity);
        _itemsContainer.SetActive(true);
    }

    private void SpawnPlayer()
    {
        _levelView.CinematicCameraHolder.SetActive(false);

        var point = _levelView.StartPoint;

        var player = _levelView.PlayerController;

        player.transform.rotation = point.rotation;

        _player.Initialize(point.position);
    }
}

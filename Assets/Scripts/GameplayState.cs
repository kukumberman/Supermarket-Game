using Game;
using Game.Core;
using Game.Level;
using Game.Managers;
using Game.States;
using Injection;
using UnityEngine;

public sealed class GameplayState : GameState
{
    [Inject] private GameStartBehaviour _gameStart;
    [Inject] private Context _context;
    [Inject] private LevelView _levelView;
    [Inject] private InputManager _inputManager;
    [Inject] private Timer _timer;
    [Inject] private HudManager _hudManager;
    [Inject] private AudioManager _audioManager;

    private Vector2 _moveInput;
    private Vector2 _lookInput;

    private IPlayerController _player;
    private PickupManager _pickupManager;
    private InteractManager _interactManager;

    private GameMode _currentGameMode;

    private InputType[] _inputTypes = new InputType[] { InputType.Keyboard, InputType.Mobile };
    private int _currentInputTypeIndex;

    private JukeboxView[] _jukeboxes;

    //test - jitter in fixed update, not sure why, use default update
    private bool _updateGrabInFixedUpdate = false;

    public override void Initialize()
    {
        _inputManager.OnInputTypeChanged += InputManager_OnInputTypeChanged;

        _player = _levelView.PlayerController.GetComponent<IPlayerController>();

        if (_player == null)
        {
            Debug.LogError("LevelView.PlayerController gameObject should have component that implements IPlayerController interface");
        }

        _pickupManager = new PickupManager();
        _interactManager = new InteractManager(_levelView.PlayerController, _player.Camera, _levelView.InteractableItemLayerMask);

        _currentGameMode = GetInitialGameMode(_gameStart.GameModeType);

        var userSettingsController = new UserSettingsController();
        
        _context.InstallByType(_player, typeof(IPlayerController));
        _context.Install(_pickupManager);
        _context.Install(_interactManager);
        _context.Install(userSettingsController);
        _context.Install(_currentGameMode);
        _context.ApplyInstall();

        userSettingsController.ApplyAll();

        _pickupManager.Init();

        _audioManager.PlayBackground();

        _timer.TICK += Timer_TICK;
        _timer.FIXED_TICK += Timer_FIXED_TICK;

        _pickupManager.OnItemPickup += PickupManager_OnItemPickup;

        _jukeboxes = Object.FindObjectsOfType<JukeboxView>();

        SubscribeToJukeboxes();

        DownloadUserMusic();

        _inputManager.SetInputType(GetDefaultInputType());

        _currentGameMode.Initialize();
    }


    public override void Dispose()
    {
        _currentGameMode.Dispose();

        UnsubscribeToJukeboxes();

        _pickupManager.OnItemPickup -= PickupManager_OnItemPickup;

        _inputManager.OnInputTypeChanged -= InputManager_OnInputTypeChanged;

        _timer.TICK -= Timer_TICK;
        _timer.FIXED_TICK -= Timer_FIXED_TICK;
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
                _hudManager.ShowAdditional<SettingsViewMediator>();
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

    private void PickupManager_OnItemPickup()
    {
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

    private void ToggleShoppingListVisibility()
    {
        if (_hudManager.IsShowed<ShoppingListMediator>())
        {
            _hudManager.HideAdditional<ShoppingListMediator>();
        }
        else
        {
            _hudManager.ShowAdditional<ShoppingListMediator>();
        }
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

        if (Input.GetKeyDown(InputManager.ToggleItemListKey) && !HasBlockingInputUI())
        {
            ToggleShoppingListVisibility();
        }

        if (Input.GetKeyDown(InputManager.JumpKey) && !HasBlockingInputUI())
        {
            _player.JumpInput(true);
        }
    }

    private void SubscribeToJukeboxes()
    {
        foreach (var item in Object.FindObjectsOfType<JukeboxView>())
        {
            item.OnHelpClicked += Jukebox_OnHelpClicked;
        }
    }

    private void UnsubscribeToJukeboxes()
    {
        foreach (var item in _jukeboxes)
        {
            item.OnHelpClicked -= Jukebox_OnHelpClicked;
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

    private async void DownloadUserMusic()
    {
        await _audioManager.LoadUserAudioClips();

        foreach (var item in _jukeboxes)
        {
            item.AddUserClips(_audioManager.UserClips);
        }
    }

    private bool HasBlockingInputUI()
    {
        return _hudManager.IsShowed<SettingsViewMediator>() || _hudManager.IsShowed<JukeboxHelpViewMediator>();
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
                Debug.LogWarning($"GameplayState - mode for [{_gameStart.GameModeType}] not implemented, used [EndlessGameMode] instead");
                return new EndlessGameMode();
        }
    }
}

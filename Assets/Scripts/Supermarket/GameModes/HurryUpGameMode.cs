using Game.Core;
using Game.Managers;
using Game.States;
using Injection;
using UnityEngine;
using Supermarket.Config;

public class GameMode : GameState
{
    [Inject] protected MobileControlsManager _mobileControlsManager;
    [Inject] protected InteractManager _interactManager;
    [Inject] protected IPlayerController _player;

    public override void Initialize()
    {
        _mobileControlsManager.OnActionButtonClicked += MobileControlsManager_OnActionButtonClicked;
    }

    public override void Dispose()
    {
        _mobileControlsManager.OnActionButtonClicked -= MobileControlsManager_OnActionButtonClicked;
    }

    private void MobileControlsManager_OnActionButtonClicked(MobileButtonActionType actionType)
    {
        if (actionType == MobileButtonActionType.Interact)
        {
            _interactManager.TryInteract();
        }
        else if (actionType == MobileButtonActionType.Grab)
        {
            _interactManager.TryGrab();
        }
        else if (actionType == MobileButtonActionType.Jump)
        {
            _player.JumpInput(true);
        }
    }
}

public sealed class EndlessGameMode : GameMode
{
    
}

public sealed class HurryUpGameMode : GameMode
{
    [Inject] private Context _context;
    [Inject] private HudManager _hudManager;
    [Inject] private Timer _timer;
    [Inject] private SupermarketGameConfig _gameConfig;
    [Inject] private PauseManager _pauseManager;

    private PickupManager _pickupManager;
    private HurryUpManager _hurryUpManager;

    private int _successCount = 0;

    public override void Initialize()
    {
        base.Initialize();

        _pickupManager = new PickupManager();

        var secondsPerRound = _gameConfig.Gameplay.SecondsPerRound;
        _hurryUpManager = new HurryUpManager(secondsPerRound);

        _context.Install(_pickupManager);
        _context.Install(_hurryUpManager);
        _context.ApplyInstall();

        _hurryUpManager.OnTimeStart += HurryUpManager_OnTimeStart;
        _hurryUpManager.OnTimeEnd += HurryUpManager_OnTimeEnd;

        _hurryUpManager.Initialize();
        _pickupManager.Initialize();

        _timer.ONE_SECOND_TICK += Timer_ONE_SECOND_TICK;
        _timer.TICK += Timer_TICK;

        _pickupManager.OnItemListGenerated += PickupManager_OnItemListGenerated;
        
        _pauseManager.OnPauseChanged += PauseManager_OnPauseChanged;

        _mobileControlsManager.OnActionButtonClicked += MobileControlsManager_OnActionButtonClicked;
    }

    public override void Dispose()
    {
        base.Dispose();

        _mobileControlsManager.OnActionButtonClicked -= MobileControlsManager_OnActionButtonClicked;

        _pauseManager.OnPauseChanged -= PauseManager_OnPauseChanged;

        _pickupManager.OnItemListGenerated -= PickupManager_OnItemListGenerated;

        _hurryUpManager.OnTimeStart -= HurryUpManager_OnTimeStart;
        _hurryUpManager.OnTimeEnd -= HurryUpManager_OnTimeEnd;

        _timer.TICK -= Timer_TICK;
        _timer.ONE_SECOND_TICK -= Timer_ONE_SECOND_TICK;

        _pickupManager.Dispose();

        DisposeUI();
    }

    private void HurryUpManager_OnTimeStart()
    {
        if (!_hudManager.IsShowed<HurryUpViewMediator>())
        {
            _hudManager.ShowAdditional<HurryUpViewMediator>();
        }
    }

    private void HurryUpManager_OnTimeEnd()
    {
        if (_hudManager.IsShowed<ShoppingListMediator>())
        {
            _hudManager.HideAdditional<ShoppingListMediator>();
        }

        _hudManager.HideAdditional<HurryUpViewMediator>();

        _hudManager.ShowAdditional<HurryUpEndViewMediator>(_successCount);
    }

    private void Timer_ONE_SECOND_TICK()
    {
        _hurryUpManager.DoSecondTick();
    }

    private void PickupManager_OnItemListGenerated()
    {
        _hurryUpManager.RestoreTime();

        _successCount += 1;
    }

    private void PauseManager_OnPauseChanged()
    {
       _hurryUpManager.IsPaused = _pauseManager.IsPaused;
    }

    private void MobileControlsManager_OnActionButtonClicked(MobileButtonActionType actionType)
    {
        if (actionType == MobileButtonActionType.ShoppingList)
        {
            ToggleShoppingListVisibility();
        }
    }

    private void Timer_TICK()
    {
        if (Input.GetKeyDown(InputManager.ToggleItemListKey)/* && !HasBlockingInputUI()*/)
        {
            ToggleShoppingListVisibility();
        }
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

    private void DisposeUI()
    {
        if (_hudManager.IsShowed<ShoppingListMediator>())
        {
            _hudManager.HideAdditional<ShoppingListMediator>();
        }

        if (_hudManager.IsShowed<HurryUpViewMediator>())
        {
            _hudManager.HideAdditional<HurryUpViewMediator>();
        }

        _hudManager.HideAdditional<HurryUpEndViewMediator>();
    }
}

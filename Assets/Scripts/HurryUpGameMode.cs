using Game.Core;
using Game.Config;
using Game.Managers;
using Injection;

public abstract class GameMode
{
    public abstract void Initialize();

    public abstract void Dispose();
}

public sealed class EndlessGameMode : GameMode
{
    public override void Initialize()
    {

    }

    public override void Dispose()
    {

    }
}

public sealed class HurryUpGameMode : GameMode
{
    [Inject] private Context _context;
    [Inject] private HudManager _hudManager;
    [Inject] private Timer _timer;
    [Inject] private PickupManager _pickupManager;
    [Inject] private GameConfig _gameConfig;

    private HurryUpManager _hurryUpManager;

    private int _successCount = 0;

    public override void Initialize()
    {
        var secondsPerRound = _gameConfig.Gameplay.SecondsPerRound;
        _hurryUpManager = new HurryUpManager(secondsPerRound);

        _context.Install(_hurryUpManager);
        _context.ApplyInstall();

        _hurryUpManager.OnTimeStart += HurryUpManager_OnTimeStart;
        _hurryUpManager.OnTimeEnd += HurryUpManager_OnTimeEnd;

        _hurryUpManager.Initialize();

        _timer.ONE_SECOND_TICK += Timer_ONE_SECOND_TICK;

        _pickupManager.OnItemListGenerated += PickupManager_OnItemListGenerated;
    }

    public override void Dispose()
    {
        _pickupManager.OnItemListGenerated -= PickupManager_OnItemListGenerated;

        _hurryUpManager.OnTimeStart -= HurryUpManager_OnTimeStart;
        _hurryUpManager.OnTimeEnd -= HurryUpManager_OnTimeEnd;

        _timer.ONE_SECOND_TICK -= Timer_ONE_SECOND_TICK;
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
}

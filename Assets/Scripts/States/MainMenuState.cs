using Game.Managers;
using Game.States;
using Injection;

public sealed class MainMenuState : GameState
{
    [Inject] private HudManager _hudManager;

    public override void Initialize()
    {
        _hudManager.ShowAdditional<MainMenuViewMediator>();
    }

    public override void Dispose()
    {
        _hudManager.HideAdditional<MainMenuViewMediator>();
    }
}

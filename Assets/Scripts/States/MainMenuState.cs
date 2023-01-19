using Game.Level;
using Game.Managers;
using Game.States;
using Injection;

public sealed class MainMenuState : GameState
{
    [Inject] private LevelView _levelView;
    [Inject] private HudManager _hudManager;

    public override void Initialize()
    {
        _levelView.CinematicCameraHolder.SetActive(true);

        _hudManager.ShowAdditional<MainMenuViewMediator>();
    }

    public override void Dispose()
    {
        _hudManager.HideAdditional<MainMenuViewMediator>();
    }
}

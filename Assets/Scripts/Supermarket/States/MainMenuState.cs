using Game.Managers;
using Game.States;
using Injection;
using Supermarket.Level;

public sealed class MainMenuState : GameState
{
    [Inject] private LevelView _levelView;
    [Inject] private HudManager _hudManager;

    public override void Initialize()
    {
        _levelView.CinematicCameraHolder.SetActive(true);
        
        _levelView.PlayerController.SetActive(false);
        _levelView.SimpleCharacter.SetActive(true);

        _hudManager.ShowAdditional<MainMenuViewMediator>();
    }

    public override void Dispose()
    {
        _levelView.PlayerController.SetActive(true);
        _levelView.SimpleCharacter.SetActive(false);

        _hudManager.HideAdditional<MainMenuViewMediator>();
    }
}

using Game.Config;
using Game.Domain;
using Injection;
using Newtonsoft.Json;

namespace Game.States
{
    public sealed class GameInitializeState : GameState
    {
        [Inject] private GameStartBehaviour _game;
        [Inject] private GameStateManager _gameStateManager;
        [Inject] private Context _context;

        private GameConfig _config;

        public override void Initialize()
        {
            _config = JsonConvert.DeserializeObject<GameConfig>(_game.Config.text);
            _context.Install(_config);
            _context.Install(GameModel.Load(_config));
            _context.ApplyInstall();

            _context.Install(new InputManager());
            _context.ApplyInstall();

            GameState next = new GameplayState();
            _gameStateManager.SwitchToState(next);
        }

        public override void Dispose()
        {
        }
    }
}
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

            var settingsManager = new UserSettingsController();

            _context.Install(new InputManager());
            _context.Install(settingsManager);
            _context.ApplyInstall();

            settingsManager.ApplyAll();
            
            var audioManager = _context.Get<AudioManager>();
            audioManager.FindUserMusicFiles();
            audioManager.LoadUserAudioClips();

            audioManager.PlayBackground();

            GameState next = GetNextState();
            _gameStateManager.SwitchToState(next);
        }

        public override void Dispose()
        {
        }

        private GameState GetNextState()
        {
            if (!_game.OverrideInitialState)
            {
                return new MainMenuState();
            }

            switch (_game.InitialState)
            {
                case StateType.Menu:
                    return new MainMenuState();
                case StateType.Gameplay:
                    return new GameplayState(_game.GameModeType);
                default:
                    Logger.LogWarning($"Initial swith for state [{_game.InitialState}] is not implemened");
                    return new MainMenuState();
            }
        }
    }
}

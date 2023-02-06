using Game;
using Game.Domain;
using Game.States;
using Injection;
using Newtonsoft.Json;
using Supermarket.Config;
using Supermarket.Enums;

namespace Supermarket.States
{
    public sealed class GameInitializeState : GameState
    {
        [Inject] private SupermarketStartBehaviour _game;
        [Inject] private GameStateManager _gameStateManager;
        [Inject] private Context _context;

        private SupermarketGameConfig _config;

        public override void Initialize()
        {
            _config = JsonConvert.DeserializeObject<SupermarketGameConfig>(_game.Config.text);
            _context.Install(_config);
            _context.Install(GameModel.Load<SupermarketGameModel>(_config));
            _context.ApplyInstall();

            var settingsManager = new SettingsManager();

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

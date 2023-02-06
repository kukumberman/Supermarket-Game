using Game.Domain;
using Game.Config;
using Supermarket.Config;
using UnityEngine;

namespace Supermarket
{
    public sealed class SupermarketGameModel : GameModel
    {
        public UserSettings Settings;

        protected override void PopulateDefaultModel(GameConfig cfg)
        {
            if (cfg is not SupermarketGameConfig config)
            {
                Debug.LogError("[SupermarketGameModel] requires [GameConfig] of type [SupermarketGameConfig]");

                Settings = new UserSettings
                {
                    Fov = 90,
                    LookSensitivity = 1,
                };

                return;
            }

            Settings = new UserSettings()
            {
                AdvancedDebug = false,
                Fov = config.Settings.FovDefault,
                LookSensitivity = config.Settings.LookSensitivityDefault,
                SoundEnabled = true,
                MusicEnabled = true,
                SoundVolume = 1f,
                MusicVolume = 1f,
            };
        }
    }
}

using System;
using Core;
using Game.Config;
using Game.Core;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Domain
{
    public sealed class GameModel : Observable
    {
        private const string SAVE_KEY = "model";

        public UserSettings Settings;

        //test
        private static readonly ISaveSystem SAVE_SYSTEM = new FileSaveSystem();

        private static void PopulateDefaultModel(GameModel model, GameConfig config)
        {
            model.Settings = new UserSettings()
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

        public static GameModel Load(GameConfig config)
        {
            GameModel result = new GameModel();

            try
            {
                var data = SAVE_SYSTEM.GetString(SAVE_KEY);
                if (string.IsNullOrEmpty(data))
                {
                    PopulateDefaultModel(result, config);

                    return result;
                }

                result = JsonConvert.DeserializeObject<GameModel>(data);
            }
            catch (Exception e)
            {
                PopulateDefaultModel(result, config);

                Logger.LogException(e);
            }

            return result;
        }

        public void Save()
        {
            var settings = new JsonSerializerSettings();
            settings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            settings.Formatting = Formatting.Indented;

            try
            {
                SAVE_SYSTEM.SetString(SAVE_KEY, JsonConvert.SerializeObject(this, settings));
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
        }

        public static void Reset()
        {
            SAVE_SYSTEM.Remove(SAVE_KEY);
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("Tools/Remove model")]
#endif
        private static void Remove()
        {
            var saveSystems = new ISaveSystem[]
            {
                new FileSaveSystem(),
                new PlayerPrefsSaveSystem()
            };

            foreach (var system in saveSystems)
            {
                system.Remove(SAVE_KEY);
            }

            PlayerPrefs.DeleteAll();
        }
    }
}
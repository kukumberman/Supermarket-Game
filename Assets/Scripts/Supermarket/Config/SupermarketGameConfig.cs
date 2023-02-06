using System.Collections.Generic;
using Game.Config;

namespace Supermarket.Config
{
    public sealed class SupermarketGameConfig : GameConfig
    {
        public ConfigGameplay Gameplay;
        public ConfigSettings Settings;
        public bool RandomizeItemLists;
        public List<List<ConfigItemToPickup>> ItemLists;
    }

    public sealed class ConfigGameplay
    {
        public int SecondsPerRound;
    }

    public sealed class ConfigSettings
    {
        public int FovDefault;
        public int FovMin;
        public int FovMax;
        public float LookSensitivityDefault;
        public float LookSensitivityMin;
        public float LookSensitivityMax;
    }
}

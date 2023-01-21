using System.Collections.Generic;

namespace Game.Config
{
    public sealed class GameConfig
    {
        public ConfigGameplay Gameplay;
        public ConfigSettings Settings;
        public bool RandomizeItemLists;
        public List<List<ConfigItemToPickup>> ItemLists;
    }
}

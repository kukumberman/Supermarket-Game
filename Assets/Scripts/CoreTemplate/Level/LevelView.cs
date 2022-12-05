using Core;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Level
{
    public sealed class LevelView : BehaviourComponent
    {
        [SerializeField]
        public PlayerView PlayerView;

        [SerializeField]
        public List<PickableItemView> PickableItems;
    }
}
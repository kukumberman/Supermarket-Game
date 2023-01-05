using Core;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Level
{
    public sealed class LevelView : BehaviourComponent
    {
        [SerializeField]
        public GameObject PlayerController;

        [SerializeField]
        public LayerMask InteractableItemLayerMask;

        [SerializeField]
        public GameObject GraphyPluginContainer;
    }
}
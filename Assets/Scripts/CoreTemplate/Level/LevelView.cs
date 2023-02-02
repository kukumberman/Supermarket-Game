using Core;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Level
{
    public sealed class LevelView : BehaviourComponent
    {
        [SerializeField]
        public GameObject SimpleCharacter;

        [SerializeField]
        public GameObject PlayerController;

        [SerializeField]
        public Transform StartPoint;

        [SerializeField]
        public GameObject CinematicCameraHolder;

        [SerializeField]
        public GameObject ItemsContainerPrefab;

        [SerializeField]
        public LayerMask InteractableItemLayerMask;

        [SerializeField]
        public GameObject GraphyPluginContainer;
    }
}
using UnityEngine;

namespace Supermarket.Level
{
    public sealed class LevelView : MonoBehaviour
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
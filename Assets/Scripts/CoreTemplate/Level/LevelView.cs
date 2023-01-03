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

        private void Start()
        {
            CachePickableItems();
        }

        [ContextMenu(nameof(CachePickableItems))]
        private void CachePickableItems()
        {
            var items = FindObjectsOfType<PickableItemView>();
            PickableItems.Clear();
            PickableItems.AddRange(items);
        }
    }
}
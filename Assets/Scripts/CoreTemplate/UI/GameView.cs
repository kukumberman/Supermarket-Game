using Game.Managers;
using Game.UI.Pool;
using UnityEngine;

namespace Game.UI
{
    public sealed class GameView : MonoBehaviour
    {
        [SerializeField] public Camera Camera;
        [SerializeField] public Canvas Canvas;

        [Space]
        [SerializeField] private Transform _parentLayerDefault;
        [SerializeField] private Transform _parentLayerOverlay;
        [SerializeField] private Transform _parentLayerWindow;

        [Space]

        [SerializeField]
        public JoystickView MoveJoystick;

        [SerializeField]
        public InvisibleJoystickView InvisibleJoystick;

        public Transform GetParentUI(CanvasLayer layer)
        {
            switch (layer)
            {
                case CanvasLayer.Overlay:
                    return _parentLayerOverlay;
                case CanvasLayer.Window:
                    return _parentLayerWindow;
                default:
                    return _parentLayerDefault;
            }
        }
    }
}
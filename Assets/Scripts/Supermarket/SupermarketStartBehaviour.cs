using Supermarket.Enums;
using UnityEngine;

namespace Supermarket
{
    public class SupermarketStartBehaviour : MonoBehaviour
    {
        [SerializeField] public TextAsset Config;
        [SerializeField] public bool OverrideInitialState;
        [SerializeField] public GameModeType GameModeType;
        [SerializeField] public StateType InitialState;
    }
}

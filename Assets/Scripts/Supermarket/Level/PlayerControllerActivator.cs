using Supermarket.Level;
using UnityEngine;

[ExecuteInEditMode]
public class PlayerControllerActivator : MonoBehaviour
{
    private void OnEnable()
    {
        var levelView = FindObjectOfType<LevelView>();
        levelView.PlayerController = gameObject;
    }
}

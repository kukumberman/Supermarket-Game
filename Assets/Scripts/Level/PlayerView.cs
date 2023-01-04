using UnityEngine;

public class PlayerView : MonoBehaviour
{
    [SerializeField]
    public float Speed = 2;

    [SerializeField]
    public Transform Head;

    [SerializeField]
    public Camera Camera;

    [SerializeField]
    public CharacterController CharacterController;
}

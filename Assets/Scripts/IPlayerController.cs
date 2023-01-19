using UnityEngine;

public interface IPlayerController
{
    public Camera Camera { get; }

    public void MoveInput(Vector2 newMoveDirection);

    public void LookInput(Vector2 newLookDirection);

    public void JumpInput(bool newJumpState);

    public void SprintInput(bool newSprintState);

    public void Initialize(Vector3 position);
}

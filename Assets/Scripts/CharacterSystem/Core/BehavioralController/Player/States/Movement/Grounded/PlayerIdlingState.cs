using UnityEngine;

public class PlayerIdlingState : PlayerGroundedState
{
    public PlayerIdlingState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        stateMachine.TargetSpeed = 0f;
    }

    public override void Update()
    {
        base.Update();
        CameraBasedMove();

        if (InputManager.Instance.MoveInput != Vector2.zero)
        {
            stateMachine.ChangeState(
                InputManager.Instance.IsRunning ? stateMachine.RunningState : stateMachine.WalkingState);
        }
    }
}

using UnityEngine;

public class PlayerWalkingState : PlayerGroundedState
{
    public PlayerWalkingState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        stateMachine.TargetSpeed = player.Stats.WalkSpeed;
    }

    public override void Update()
    {
        base.Update();
        CameraBasedMove();

        if (InputManager.Instance.MoveInput == Vector2.zero)
        {
            stateMachine.ChangeState(stateMachine.IdlingState);
            return;
        }

        if (InputManager.Instance.IsRunning)
        {
            stateMachine.ChangeState(stateMachine.RunningState);
        }
    }
}

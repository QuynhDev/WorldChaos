using UnityEngine;

public class PlayerRunningState : PlayerGroundedState
{
    public PlayerRunningState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        stateMachine.TargetSpeed = player.Stats.RunSpeed;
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

        if (!InputManager.Instance.IsRunning)
        {
            stateMachine.ChangeState(stateMachine.WalkingState);
        }
    }
}

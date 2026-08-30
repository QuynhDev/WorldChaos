using UnityEngine;

public class PlayerJumpingState : PlayerAirborneState
{
    public PlayerJumpingState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        stateMachine.VerticalVelocity = Mathf.Sqrt(player.Stats.JumpHeight * -2f * playerConfig.Gravity);
    }

    public override void Update()
    {
        base.Update();

        if (stateMachine.VerticalVelocity <= 0f)
        {
            stateMachine.ChangeState(stateMachine.FallingState);
        }
    }
}

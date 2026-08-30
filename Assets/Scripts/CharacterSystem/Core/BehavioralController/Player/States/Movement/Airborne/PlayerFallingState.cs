using UnityEngine;

public class PlayerFallingState : PlayerAirborneState
{
    public PlayerFallingState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update(); 

        if (stateMachine.IsGrounded) 
        {
            stateMachine.ChangeState(stateMachine.IdlingState);
        }
    }
}

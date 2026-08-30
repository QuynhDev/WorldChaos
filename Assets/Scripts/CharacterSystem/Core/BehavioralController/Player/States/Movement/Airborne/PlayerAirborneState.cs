using UnityEngine;

public abstract class PlayerAirborneState : PlayerMovementState
{
    public PlayerAirborneState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Vector3 horizontalVelocity = characterController.velocity;
        horizontalVelocity.y = 0f;
        stateMachine.AirborneHorizontalVelocity = horizontalVelocity;
    }
    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        HandleGravity();

        characterController.Move(
        stateMachine.AirborneHorizontalVelocity * Time.deltaTime 
        + new Vector3(0f, stateMachine.VerticalVelocity, 0f) * Time.deltaTime);
    }

    private void HandleGravity()
    {
        if (stateMachine.VerticalVelocity > playerConfig.TerminalVerticalVelocity)
            stateMachine.VerticalVelocity += playerConfig.Gravity * Time.deltaTime;
    }
}

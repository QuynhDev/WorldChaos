using UnityEngine;

public abstract class PlayerGroundedState : PlayerMovementState
{
    protected PlayerGroundedState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        InputManager.Instance.JumpEvent += HandleJumpInput;
    }

    public override void Exit()
    {
        base.Exit();
        InputManager.Instance.JumpEvent -= HandleJumpInput;
    }

    public override void Update()
    {
        base.Update();
        HandleGravity();

        if (!stateMachine.IsGrounded)
        {
            stateMachine.ChangeState(stateMachine.FallingState);
            return;
        }
    }

    private void HandleGravity()
    {
        if (stateMachine.VerticalVelocity <= 0f)
            stateMachine.VerticalVelocity = -2f;
    }

    private void HandleJumpInput()
    {
        if (stateMachine.IsGrounded)
            stateMachine.ChangeState(stateMachine.JumpingState);
    }

    protected void CameraBasedMove()
    {
        Vector2 moveInput = InputManager.Instance.MoveInput;
        Vector3 inputDirection = new Vector3(moveInput.x, 0f, moveInput.y).normalized;

        if (moveInput != Vector2.zero)
        {
            float cameraYaw = stateMachine.playerBehavioralController.CameraController.CameraYaw;

            stateMachine.TargetRotation =
                Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + cameraYaw;
        }

        float rotation = Mathf.SmoothDampAngle(
            characterController.transform.eulerAngles.y,
            stateMachine.TargetRotation,
            ref stateMachine.RotationVelocity,
            playerConfig.RotationSmoothTime
        );
        characterController.transform.rotation = Quaternion.Euler(0f, rotation, 0f);

        float currentHorizontalSpeed = new Vector3(
            characterController.velocity.x, 0f, characterController.velocity.z).magnitude;

        float speedOffset = 0.1f;
        stateMachine.CurrentSpeed = (currentHorizontalSpeed < stateMachine.TargetSpeed - speedOffset ||
                                      currentHorizontalSpeed > stateMachine.TargetSpeed + speedOffset)
            ? Mathf.Lerp(currentHorizontalSpeed, stateMachine.TargetSpeed, Time.deltaTime * playerConfig.SpeedChangeRate)
            : stateMachine.TargetSpeed;

        Vector3 targetDirection = Quaternion.Euler(0f, stateMachine.TargetRotation, 0f) * Vector3.forward;

        characterController.Move(
            targetDirection.normalized * (stateMachine.CurrentSpeed * Time.deltaTime)
            + new Vector3(0f, stateMachine.VerticalVelocity, 0f) * Time.deltaTime
        );
    }
}

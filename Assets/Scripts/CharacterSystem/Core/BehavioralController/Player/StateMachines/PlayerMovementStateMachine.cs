using UnityEngine;

[System.Serializable]
public class PlayerMovementStateMachine : StateMachine
{
    public PlayerBehavioralController playerBehavioralController { get; }

    // Context Data
    public float TargetSpeed; 
    public float CurrentSpeed;

    public float TargetRotation;
    public float RotationVelocity;

    public float VerticalVelocity;
    public Vector3 AirborneHorizontalVelocity;

    public bool IsGrounded; 

    // States
    public PlayerIdlingState IdlingState { get; }
    public PlayerWalkingState WalkingState { get; }
    public PlayerRunningState RunningState { get; }
    public PlayerSprintingState SprintingState { get; }

    public PlayerJumpingState JumpingState { get; }
    public PlayerFallingState FallingState { get; }

    public PlayerMovementStateMachine(PlayerBehavioralController playerBehavioralController)
    {
        this.playerBehavioralController = playerBehavioralController;

        IdlingState = new PlayerIdlingState(this);
        WalkingState = new PlayerWalkingState(this);
        RunningState = new PlayerRunningState(this);
        SprintingState = new PlayerSprintingState(this);

        JumpingState = new PlayerJumpingState(this);
        FallingState = new PlayerFallingState(this);
    }
}



using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Windows;

public abstract class PlayerMovementState : IState
{
    protected PlayerMovementStateMachine stateMachine;
    protected CharacterController characterController;
    protected Player player; 

    protected readonly PlayerConfig playerConfig;

    public PlayerMovementState (PlayerMovementStateMachine playerMovementStateMachine)
    {
        stateMachine = playerMovementStateMachine; 
        characterController = playerMovementStateMachine.playerBehavioralController.CharacterController;
        player = playerMovementStateMachine.playerBehavioralController.Player;

        playerConfig = stateMachine.playerBehavioralController.Player.PlayerConfig; 

        if (playerConfig.GroundLayers == 0)
            Debug.LogWarning("GroundLayers is not set in PlayerGroundedStateConfig! CheckGrounded() will not detect any ground.");
    }

    public virtual void Enter()
    {
    }

    public virtual void Exit()
    {
    }

    public virtual void Update()
    {
        CheckGrounded();
    }

    private void CheckGrounded()
    {
        Vector3 spherePosition = new Vector3(
            characterController.transform.position.x,
            characterController.transform.position.y - playerConfig.GroundedOffset,
            characterController.transform.position.z
        );

        stateMachine.IsGrounded = Physics.CheckSphere(
            spherePosition,
            playerConfig.GroundedRadius,
            playerConfig.GroundLayers,
            QueryTriggerInteraction.Ignore
        );
    }
}

using UnityEngine;

[RequireComponent(typeof(Player))]
[RequireComponent(typeof(CameraController))]
[RequireComponent(typeof(CharacterController))]
public class PlayerBehavioralController : MonoBehaviour
{
    // Components
    public Player Player { get; private set; } 
    public CameraController CameraController { get; private set; }
    public CharacterController CharacterController { get; private set; }

    // StateMachine
    private PlayerMovementStateMachine playerMovementStateMachine;

    private void Awake()
    {
        Player = GetComponent<Player>();
        CameraController = GetComponent<CameraController>(); 
        CharacterController = GetComponent<CharacterController>(); 

        playerMovementStateMachine = new PlayerMovementStateMachine(this); 
    }

    private void Start()
    {
        playerMovementStateMachine.ChangeState(playerMovementStateMachine.IdlingState);
    }

    private void Update()
    {
        playerMovementStateMachine.Update(); 
    }

    // Draw Gizmos
    private void OnDrawGizmosSelected()
    {
        DrawGroundCheckSphere();
    }

    private void DrawGroundCheckSphere() 
    {
        if (playerMovementStateMachine == null || Player == null) return; 

        Color transparentGreen = new Color(0f, 1f, 0f, 0.35f);
        Color transparentRed = new Color(1f, 0f, 0f, 0.35f);

        Gizmos.color = playerMovementStateMachine.IsGrounded ? transparentGreen : transparentRed;
        
        Vector3 spherePosition = new Vector3(
            transform.position.x,
            transform.position.y - Player.PlayerConfig.GroundedOffset,
            transform.position.z
        );

        Gizmos.DrawSphere(spherePosition, Player.PlayerConfig.GroundedRadius);
    }
}

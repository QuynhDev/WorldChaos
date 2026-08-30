using UnityEngine;

public abstract class CharacterConfig : ScriptableObject
{
    [field: SerializeField] public float BaseHealth { get; private set; } = 100f;
    [field: SerializeField] public float BaseHealRate { get; private set; } = 1f; // Per second

    [field: SerializeField] [field: Range(0f, 25f)] public float BaseWalkSpeed { get; private set; } = 2f;
    [field: SerializeField] [field: Range(0f, 25f)] public float BaseRunSpeed { get; private set; } = 5f;

    [field: SerializeField] public float BaseJumpHeight { get; private set; } = 2f;
    [field: SerializeField] public float JumpCooldown { get; private set; } = 0.1f;

    [field: SerializeField] [field: Range(0f, 25f)] public float SpeedChangeRate { get; private set; } = 10.0f;
    [field: SerializeField] [field: Range(0f, 0.3f)] public float RotationSmoothTime { get; private set; } = 0.12f;

    [field: SerializeField] public float GroundedOffset { get; private set; } = -0.14f;
    [field: SerializeField] public float GroundedRadius { get; private set; } = 0.28f;
    [field: SerializeField] public LayerMask GroundLayers { get; private set; }

    [field: SerializeField] public float Gravity { get; private set; } = -9.8f;
    [field: SerializeField] public float TerminalVerticalVelocity { get; private set; } = -53f;
}

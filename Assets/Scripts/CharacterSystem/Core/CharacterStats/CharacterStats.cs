using UnityEngine;

public abstract class CharacterStats
{
    public float MaxHealth;
    public float Health;
    public float HealRate;

    public float WalkSpeed;
    public float RunSpeed;
    public float JumpHeight;

    public CharacterStats(CharacterConfig config)
    {
        MaxHealth = config.BaseHealth;
        Health = config.BaseHealth;
        HealRate = config.BaseHealRate;

        WalkSpeed = config.BaseWalkSpeed;
        RunSpeed = config.BaseRunSpeed;
        JumpHeight = config.BaseJumpHeight;
    }
}

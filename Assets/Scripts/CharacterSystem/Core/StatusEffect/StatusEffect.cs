using UnityEngine;

public abstract class StatusEffect
{
    public enum EffectType
    {
        Buff,
        Debuff
    }

    public string EffectName { get; }
    public EffectType Type { get; }
    public float Duration { get; }

    public StatusEffect(string name, EffectType type, float duration)
    {
        EffectName = name;
        Type = type;
        Duration = duration; 
    }

    public abstract void Apply();
    public abstract void UpdateEffect();
    public abstract void Remove(); 
}

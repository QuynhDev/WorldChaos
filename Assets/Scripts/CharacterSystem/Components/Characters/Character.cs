using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Character : MonoBehaviour
{
    [field: SerializeField] public PlayerStats Stats { get; protected set; }

    public event Action OnHealthChanged;
    public event Action OnDeath;

    private List<StatusEffect> activeEffects = new List<StatusEffect>();

    protected virtual void Update()
    {
        HandleStatusEffects();
    }

    public virtual void TakeDamage(float amount)
    {
        if (Stats.Health <= 0) return;

        Stats.Health = Mathf.Max(Stats.Health - amount, 0);
        OnHealthChanged?.Invoke();

        if (Stats.Health <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        OnDeath?.Invoke();
        Debug.Log($"{gameObject.name} died!");
    }

    public void ApplyEffect(StatusEffect effect) { }
    private void HandleStatusEffects() { }
}

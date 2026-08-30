using UnityEngine;

[CreateAssetMenu(menuName = "Character System/Elemental System/Elemental Profile")]
public class ElementProfile : ScriptableObject
{
    [field: SerializeField] public string ElementName { get; private set; }
    [field: SerializeField] public float MaxUnit { get; private set; } = 4f;
    [field: SerializeField] public Color Color { get; private set; }
    [field: SerializeField] public StatusEffect StatusEffect { get; private set; }
}

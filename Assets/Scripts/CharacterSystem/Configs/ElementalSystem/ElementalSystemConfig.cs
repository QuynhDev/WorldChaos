using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Character System/Elemental System/System Config")]
public class ElementalSystemConfig : ScriptableObject
{
    [field: SerializeField] public List<ElementProfile> profiles { get; private set; } = new List<ElementProfile>();
}

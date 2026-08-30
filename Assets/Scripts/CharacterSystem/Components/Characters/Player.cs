using UnityEngine;

public class Player : Character
{
    [field: SerializeField] public PlayerConfig PlayerConfig { get; private set; }

    private PlayerStats playerStats; 

    private void Awake()
    {
        if (PlayerConfig == null)
        {
            Debug.LogError("PlayerConfig not assigned!");
        }

        playerStats = new PlayerStats(PlayerConfig);
        Stats = playerStats;
    }
}

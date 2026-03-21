using UnityEngine;

/// <summary>
/// Defines a single difficulty tier with score threshold and gameplay parameters.
/// Uses public fields intentionally as a plain data struct for Unity serialization.
/// </summary>
[System.Serializable]
public struct DifficultyTier
{
    [SerializeField]
    [Tooltip("Display name for this tier")]
    private string tierName;

    [SerializeField]
    [Tooltip("Minimum score to activate this tier")]
    private int scoreThreshold;

    [SerializeField]
    [Tooltip("Gap size between top and bottom pillars")]
    [Range(5f, 14f)] private float gapSize;

    [SerializeField]
    [Tooltip("Horizontal movement speed of pillars")]
    [Range(1f, 10f)] private float pillarSpeed;

    [SerializeField]
    [Tooltip("Time in seconds between pillar spawns")]
    [Range(0.5f, 5f)] private float spawnInterval;

    /// <summary>Display name for this tier.</summary>
    public string TierName => tierName;

    /// <summary>Minimum score to activate this tier.</summary>
    public int ScoreThreshold => scoreThreshold;

    /// <summary>Gap size between top and bottom pillars.</summary>
    public float GapSize => gapSize;

    /// <summary>Horizontal movement speed of pillars.</summary>
    public float PillarSpeed => pillarSpeed;

    /// <summary>Time in seconds between pillar spawns.</summary>
    public float SpawnInterval => spawnInterval;
}

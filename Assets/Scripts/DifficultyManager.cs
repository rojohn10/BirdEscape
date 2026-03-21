using UnityEngine;

/// <summary>
/// Manages progressive difficulty based on the player's current score.
/// Evaluates score against configured tiers and caches current gameplay parameters.
/// </summary>
[DefaultExecutionOrder(-100)]
public class DifficultyManager : MonoBehaviour
{
    /// <summary>
    /// Singleton instance for global access.
    /// </summary>
    public static DifficultyManager Instance { get; private set; }

    [SerializeField] private DifficultyConfig config;

    private int currentTierIndex;
    private float currentGapSize;
    private float currentPillarSpeed;
    private float currentSpawnInterval;

    /// <summary>
    /// Zero-based index of the current difficulty tier.
    /// </summary>
    public int CurrentTierIndex => currentTierIndex;

    /// <summary>
    /// Cached gap size for the current tier.
    /// </summary>
    public float CurrentGapSize => currentGapSize;

    /// <summary>
    /// Cached pillar speed for the current tier.
    /// </summary>
    public float CurrentPillarSpeed => currentPillarSpeed;

    /// <summary>
    /// Cached spawn interval for the current tier.
    /// </summary>
    public float CurrentSpawnInterval => currentSpawnInterval;

    /// <summary>
    /// The currently active difficulty tier.
    /// </summary>
    public DifficultyTier CurrentTier
    {
        get
        {
            if (config == null || config.TierCount == 0)
                return default;

            return config.GetTier(currentTierIndex);
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            if (config == null)
            {
                Debug.LogError("DifficultyManager: No DifficultyConfig assigned. Difficulty system disabled.", this);
                return;
            }

            CacheTierValues();
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    /// <summary>
    /// Evaluates the given score and updates the current tier if a threshold is crossed.
    /// Call this whenever the player's score changes.
    /// </summary>
    /// <param name="score">The player's current score.</param>
    public void EvaluateScore(int score)
    {
        if (config == null || config.TierCount == 0)
            return;

        int newTierIndex = 0;

        for (int i = config.TierCount - 1; i >= 0; i--)
        {
            if (score >= config.GetTier(i).ScoreThreshold)
            {
                newTierIndex = i;
                break;
            }
        }

        if (newTierIndex != currentTierIndex)
        {
            currentTierIndex = newTierIndex;
            CacheTierValues();
        }
    }

    /// <summary>
    /// Resets difficulty to the first tier. Call on game over or restart.
    /// </summary>
    public void ResetDifficulty()
    {
        currentTierIndex = 0;
        CacheTierValues();
    }

    /// <summary>
    /// Caches scalar values from the current tier to avoid per-frame struct copies.
    /// </summary>
    private void CacheTierValues()
    {
        if (config == null || config.TierCount == 0)
        {
            Debug.LogError("DifficultyManager: No config assigned or config has no tiers.", this);
            return;
        }

        DifficultyTier tier = config.GetTier(currentTierIndex);
        currentGapSize = tier.GapSize;
        currentPillarSpeed = tier.PillarSpeed;
        currentSpawnInterval = tier.SpawnInterval;
    }
}

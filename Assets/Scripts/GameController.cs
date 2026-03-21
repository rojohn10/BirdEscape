using UnityEngine;

/// <summary>
/// Controls the main game loop, pillar spawning, and singleton access.
/// </summary>
public class GameController : MonoBehaviour
{
    [SerializeField] private Bird bird;
    [SerializeField] private Pillar pillarPrefab;
    [SerializeField] private float defaultSpawnInterval = 1.5f;

    private float spawnTimer;
    private bool gameStarted;

    /// <summary>
    /// Singleton instance of the GameController.
    /// </summary>
    public static GameController Instance { get; private set; }

    /// <summary>
    /// Reference to the bird for external access.
    /// </summary>
    public Bird Bird => bird;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Application.targetFrameRate = 60;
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
    /// Signals that the player has started the game. Enables pillar spawning.
    /// </summary>
    public void StartGame()
    {
        gameStarted = true;
    }

    /// <summary>
    /// Spawns a new pillar at the prefab's position and rotation.
    /// </summary>
    public void SpawnPillar()
    {
        if (pillarPrefab != null)
        {
            Instantiate(pillarPrefab, pillarPrefab.transform.position, pillarPrefab.transform.rotation);
        }
    }

    private void Update()
    {
        if (!gameStarted || Time.timeScale == 0f)
            return;

        spawnTimer += Time.deltaTime;

        float interval = GetSpawnInterval();

        if (spawnTimer >= interval)
        {
            SpawnPillar();
            spawnTimer = 0f;
        }
    }

    /// <summary>
    /// Gets the current spawn interval from DifficultyManager, or falls back to the default.
    /// </summary>
    private float GetSpawnInterval()
    {
        if (DifficultyManager.Instance == null)
            return defaultSpawnInterval;

        float interval = DifficultyManager.Instance.CurrentSpawnInterval;
        return interval > 0f ? interval : defaultSpawnInterval;
    }
}

using UnityEngine;

/// <summary>
/// Controls the movement and positioning of a pillar pair.
/// </summary>
public class Pillar : MonoBehaviour
{
    [SerializeField] private float maxY = -2f;
    [SerializeField] private float minY = -6f;
    [SerializeField] private float speed = 3f;
    [SerializeField] private GameObject topPillar;
    [SerializeField] private GameObject bottomPillar;

    private const float OffScreenX = -3.5f;
    private const float DefaultGap = 10f;

    private float activeGap = DefaultGap;
    private float activeSpeed;

    private void Start()
    {
        activeSpeed = speed;
        ApplyDifficultySettings();
        SetPillars();
    }

    /// <summary>
    /// Applies gap size and speed from DifficultyManager if available.
    /// Falls back to SerializeField defaults if no manager exists.
    /// </summary>
    private void ApplyDifficultySettings()
    {
        if (DifficultyManager.Instance == null)
            return;

        float tierGap = DifficultyManager.Instance.CurrentGapSize;
        float tierSpeed = DifficultyManager.Instance.CurrentPillarSpeed;

        if (tierGap > 0f)
            activeGap = tierGap;

        if (tierSpeed > 0f)
            activeSpeed = tierSpeed;
    }

    /// <summary>
    /// Randomizes the vertical positions of the top and bottom pillars to create a gap.
    /// </summary>
    private void SetPillars()
    {
        if (topPillar == null || bottomPillar == null)
            return;

        float botY = Random.Range(minY, maxY);
        bottomPillar.transform.localPosition = new Vector3(0, botY, 0);
        topPillar.transform.localPosition = new Vector3(0, botY + activeGap, 0);
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        transform.position += Vector3.left * activeSpeed * Time.deltaTime;

        if (transform.position.x < OffScreenX)
        {
            Destroy(gameObject);
        }
    }
}

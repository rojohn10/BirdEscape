using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ScriptableObject holding difficulty tier definitions.
/// Create via Assets > Create > Bird Escape > Difficulty Config.
/// </summary>
[CreateAssetMenu(fileName = "DifficultyConfig", menuName = "Bird Escape/Difficulty Config")]
public class DifficultyConfig : ScriptableObject
{
    [Tooltip("Difficulty tiers ordered by ascending score threshold. First tier is the default.")]
    [SerializeField] private DifficultyTier[] tiers;

    /// <summary>
    /// Read-only access to all configured difficulty tiers.
    /// </summary>
    public IReadOnlyList<DifficultyTier> Tiers => tiers;

    /// <summary>
    /// Number of difficulty tiers.
    /// </summary>
    public int TierCount => tiers != null ? tiers.Length : 0;

    /// <summary>
    /// Gets the tier at the specified index.
    /// </summary>
    /// <param name="index">Zero-based tier index.</param>
    /// <returns>The difficulty tier at the given index.</returns>
    public DifficultyTier GetTier(int index)
    {
        if (tiers == null || index < 0 || index >= tiers.Length)
        {
            Debug.LogError($"DifficultyConfig: Invalid tier index {index}. Returning default tier.");
            return default;
        }

        return tiers[index];
    }
}

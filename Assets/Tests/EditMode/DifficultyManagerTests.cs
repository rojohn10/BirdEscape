using NUnit.Framework;
using UnityEngine;

public class DifficultyManagerTests
{
    private static readonly System.Reflection.BindingFlags NonPublicInstance =
        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

    private GameObject managerObject;
    private DifficultyManager difficultyManager;
    private DifficultyConfig config;

    [SetUp]
    public void SetUp()
    {
        if (DifficultyManager.Instance != null)
            Object.DestroyImmediate(DifficultyManager.Instance.gameObject);

        config = ScriptableObject.CreateInstance<DifficultyConfig>();

        var tiers = new DifficultyTier[]
        {
            CreateTier("Easy", 0, 12f, 2f, 3f),
            CreateTier("Medium", 6, 10f, 3f, 2.5f),
            CreateTier("Hard", 16, 8f, 4f, 2f),
            CreateTier("Expert", 31, 7f, 5f, 1.5f)
        };

        var tiersField = typeof(DifficultyConfig).GetField("tiers", NonPublicInstance);
        Assert.IsNotNull(tiersField, "tiers field not found on DifficultyConfig");
        tiersField.SetValue(config, tiers);

        managerObject = new GameObject();
        difficultyManager = managerObject.AddComponent<DifficultyManager>();
        AssignConfigAndAwake(difficultyManager, config);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(managerObject);
        Object.DestroyImmediate(config);
    }

    [Test]
    public void DefaultTier_IsFirstTier()
    {
        Assert.AreEqual(0, difficultyManager.CurrentTierIndex);
        Assert.AreEqual("Easy", difficultyManager.CurrentTier.TierName);
    }

    [Test]
    public void EvaluateScore_StaysOnFirstTier_WhenBelowSecondThreshold()
    {
        difficultyManager.EvaluateScore(3);

        Assert.AreEqual(0, difficultyManager.CurrentTierIndex);
        Assert.AreEqual(12f, difficultyManager.CurrentTier.GapSize);
    }

    [Test]
    public void EvaluateScore_AdvancesToMedium_AtScore6()
    {
        difficultyManager.EvaluateScore(6);

        Assert.AreEqual(1, difficultyManager.CurrentTierIndex);
        Assert.AreEqual("Medium", difficultyManager.CurrentTier.TierName);
    }

    [Test]
    public void EvaluateScore_AdvancesToHard_AtScore16()
    {
        difficultyManager.EvaluateScore(16);

        Assert.AreEqual(2, difficultyManager.CurrentTierIndex);
        Assert.AreEqual("Hard", difficultyManager.CurrentTier.TierName);
    }

    [Test]
    public void EvaluateScore_AdvancesToExpert_AtScore31()
    {
        difficultyManager.EvaluateScore(31);

        Assert.AreEqual(3, difficultyManager.CurrentTierIndex);
        Assert.AreEqual("Expert", difficultyManager.CurrentTier.TierName);
    }

    [Test]
    public void EvaluateScore_StaysOnExpert_WhenScoreExceedsLastThreshold()
    {
        difficultyManager.EvaluateScore(100);

        Assert.AreEqual(3, difficultyManager.CurrentTierIndex);
        Assert.AreEqual(1.5f, difficultyManager.CurrentTier.SpawnInterval);
    }

    [Test]
    public void EvaluateScore_ExactThresholdBoundary_ActivatesTier()
    {
        difficultyManager.EvaluateScore(5);
        Assert.AreEqual(0, difficultyManager.CurrentTierIndex);

        difficultyManager.EvaluateScore(6);
        Assert.AreEqual(1, difficultyManager.CurrentTierIndex);
    }

    [Test]
    public void ResetDifficulty_ReturnsTierToZero()
    {
        difficultyManager.EvaluateScore(31);
        Assert.AreEqual(3, difficultyManager.CurrentTierIndex);

        difficultyManager.ResetDifficulty();

        Assert.AreEqual(0, difficultyManager.CurrentTierIndex);
        Assert.AreEqual("Easy", difficultyManager.CurrentTier.TierName);
    }

    [Test]
    public void EvaluateScore_ProgressesThroughAllTiers()
    {
        difficultyManager.EvaluateScore(0);
        Assert.AreEqual(0, difficultyManager.CurrentTierIndex);

        difficultyManager.EvaluateScore(6);
        Assert.AreEqual(1, difficultyManager.CurrentTierIndex);

        difficultyManager.EvaluateScore(16);
        Assert.AreEqual(2, difficultyManager.CurrentTierIndex);

        difficultyManager.EvaluateScore(31);
        Assert.AreEqual(3, difficultyManager.CurrentTierIndex);
    }

    [Test]
    public void CurrentTier_ReturnsCorrectParameters_ForEachTier()
    {
        difficultyManager.EvaluateScore(0);
        Assert.AreEqual(12f, difficultyManager.CurrentTier.GapSize);
        Assert.AreEqual(2f, difficultyManager.CurrentTier.PillarSpeed);
        Assert.AreEqual(3f, difficultyManager.CurrentTier.SpawnInterval);

        difficultyManager.EvaluateScore(6);
        Assert.AreEqual(10f, difficultyManager.CurrentTier.GapSize);
        Assert.AreEqual(3f, difficultyManager.CurrentTier.PillarSpeed);
        Assert.AreEqual(2.5f, difficultyManager.CurrentTier.SpawnInterval);
    }

    [Test]
    public void Singleton_IsSetOnAwake()
    {
        Assert.AreEqual(difficultyManager, DifficultyManager.Instance);
    }

    [Test]
    public void Singleton_IsNulledOnDestroy()
    {
        Assert.IsNotNull(DifficultyManager.Instance);

        // Manually invoke OnDestroy then DestroyImmediate (EditMode doesn't auto-call OnDestroy)
        var onDestroyMethod = typeof(DifficultyManager).GetMethod("OnDestroy", NonPublicInstance);
        Assert.IsNotNull(onDestroyMethod, "OnDestroy method not found on DifficultyManager");
        onDestroyMethod.Invoke(difficultyManager, null);
        Object.DestroyImmediate(managerObject);

        Assert.IsNull(DifficultyManager.Instance);

        // Recreate with config for TearDown safety
        managerObject = new GameObject();
        difficultyManager = managerObject.AddComponent<DifficultyManager>();
        AssignConfigAndAwake(difficultyManager, config);
    }

    [Test]
    public void EvaluateScore_NegativeScore_StaysOnFirstTier()
    {
        difficultyManager.EvaluateScore(-5);

        Assert.AreEqual(0, difficultyManager.CurrentTierIndex);
    }

    [Test]
    public void CachedValues_MatchFirstTier_OnAwake()
    {
        Assert.AreEqual(12f, difficultyManager.CurrentGapSize);
        Assert.AreEqual(2f, difficultyManager.CurrentPillarSpeed);
        Assert.AreEqual(3f, difficultyManager.CurrentSpawnInterval);
    }

    [Test]
    public void CachedValues_UpdateOnTierChange()
    {
        difficultyManager.EvaluateScore(16);

        Assert.AreEqual(8f, difficultyManager.CurrentGapSize);
        Assert.AreEqual(4f, difficultyManager.CurrentPillarSpeed);
        Assert.AreEqual(2f, difficultyManager.CurrentSpawnInterval);
    }

    [Test]
    public void CachedValues_ResetWithDifficulty()
    {
        difficultyManager.EvaluateScore(31);
        difficultyManager.ResetDifficulty();

        Assert.AreEqual(12f, difficultyManager.CurrentGapSize);
        Assert.AreEqual(2f, difficultyManager.CurrentPillarSpeed);
        Assert.AreEqual(3f, difficultyManager.CurrentSpawnInterval);
    }

    private static DifficultyTier CreateTier(string tierName, int scoreThreshold, float gapSize, float pillarSpeed, float spawnInterval)
    {
        var type = typeof(DifficultyTier);
        var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

        // Box the struct so reflection SetValue mutates the same instance
        object tier = new DifficultyTier();

        type.GetField("tierName", flags).SetValue(tier, tierName);
        type.GetField("scoreThreshold", flags).SetValue(tier, scoreThreshold);
        type.GetField("gapSize", flags).SetValue(tier, gapSize);
        type.GetField("pillarSpeed", flags).SetValue(tier, pillarSpeed);
        type.GetField("spawnInterval", flags).SetValue(tier, spawnInterval);

        return (DifficultyTier)tier;
    }

    private static void AssignConfigAndAwake(DifficultyManager manager, DifficultyConfig cfg)
    {
        var configField = typeof(DifficultyManager).GetField("config", NonPublicInstance);
        configField.SetValue(manager, cfg);

        var awakeMethod = typeof(DifficultyManager).GetMethod("Awake", NonPublicInstance);
        awakeMethod.Invoke(manager, null);
    }
}

using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class DifficultyConfigTests
{
    private static readonly System.Reflection.BindingFlags NonPublicInstance =
        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

    private DifficultyConfig config;

    [SetUp]
    public void SetUp()
    {
        config = ScriptableObject.CreateInstance<DifficultyConfig>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(config);
    }

    [Test]
    public void TierCount_ReturnsZero_WhenNoTiersConfigured()
    {
        Assert.AreEqual(0, config.TierCount);
    }

    [Test]
    public void TierCount_ReturnsCorrectCount_WhenTiersConfigured()
    {
        SetTiers(new DifficultyTier[]
        {
            CreateTier("Easy", 0),
            CreateTier("Hard", 10)
        });

        Assert.AreEqual(2, config.TierCount);
    }

    [Test]
    public void GetTier_ReturnsCorrectTier_ForValidIndex()
    {
        SetTiers(new DifficultyTier[]
        {
            CreateTier("Easy", 0, 12f),
            CreateTier("Hard", 10, 8f)
        });

        DifficultyTier tier = config.GetTier(1);

        Assert.AreEqual("Hard", tier.TierName);
        Assert.AreEqual(8f, tier.GapSize);
    }

    [Test]
    public void GetTier_ReturnsDefault_ForInvalidIndex()
    {
        SetTiers(new DifficultyTier[]
        {
            CreateTier("Easy", 0)
        });

        LogAssert.Expect(LogType.Error, "DifficultyConfig: Invalid tier index 5. Returning default tier.");
        DifficultyTier tier = config.GetTier(5);

        Assert.AreEqual(default(DifficultyTier), tier);
    }

    [Test]
    public void GetTier_ReturnsDefault_ForNegativeIndex()
    {
        SetTiers(new DifficultyTier[]
        {
            CreateTier("Easy", 0)
        });

        LogAssert.Expect(LogType.Error, "DifficultyConfig: Invalid tier index -1. Returning default tier.");
        DifficultyTier tier = config.GetTier(-1);

        Assert.AreEqual(default(DifficultyTier), tier);
    }

    [Test]
    public void Tiers_ReturnsAllConfiguredTiers()
    {
        SetTiers(new DifficultyTier[]
        {
            CreateTier("A", 0),
            CreateTier("B", 5),
            CreateTier("C", 10)
        });

        Assert.AreEqual(3, config.Tiers.Count);
        Assert.AreEqual("A", config.Tiers[0].TierName);
        Assert.AreEqual("C", config.Tiers[2].TierName);
    }

    private void SetTiers(DifficultyTier[] tiers)
    {
        var tiersField = typeof(DifficultyConfig).GetField("tiers", NonPublicInstance);
        tiersField.SetValue(config, tiers);
    }

    private static DifficultyTier CreateTier(string tierName, int scoreThreshold, float gapSize = 0f)
    {
        var type = typeof(DifficultyTier);
        var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

        object tier = new DifficultyTier();

        type.GetField("tierName", flags).SetValue(tier, tierName);
        type.GetField("scoreThreshold", flags).SetValue(tier, scoreThreshold);
        type.GetField("gapSize", flags).SetValue(tier, gapSize);

        return (DifficultyTier)tier;
    }
}

using NUnit.Framework;
using UnityEngine;

public class PillarTests
{
    private GameObject pillarObject;
    private Pillar pillar;
    private GameObject topPillarObject;
    private GameObject bottomPillarObject;

    [SetUp]
    public void SetUp()
    {
        pillarObject = new GameObject();
        pillar = pillarObject.AddComponent<Pillar>();

        topPillarObject = new GameObject();
        bottomPillarObject = new GameObject();

        // Assign pillar references via reflection (private fields)
        typeof(Pillar).GetField("topPillar", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(pillar, topPillarObject);
        typeof(Pillar).GetField("bottomPillar", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(pillar, bottomPillarObject);

        // Set activeSpeed for predictable movement
        typeof(Pillar).GetField("activeSpeed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(pillar, 3f);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(topPillarObject);
        Object.DestroyImmediate(bottomPillarObject);
        if (pillarObject != null)
            Object.DestroyImmediate(pillarObject);
    }

    [Test]
    public void SetPillars_SetsTopAndBottomLocalPositions()
    {
        // Invoke private SetPillars via reflection
        var setPillarsMethod = typeof(Pillar)
            .GetMethod("SetPillars", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        Assert.IsNotNull(setPillarsMethod, "SetPillars method not found on Pillar");
        setPillarsMethod.Invoke(pillar, null);

        float minY = (float)typeof(Pillar).GetField("minY", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .GetValue(pillar);
        float maxY = (float)typeof(Pillar).GetField("maxY", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .GetValue(pillar);

        float botY = bottomPillarObject.transform.localPosition.y;
        Assert.GreaterOrEqual(botY, minY);
        Assert.LessOrEqual(botY, maxY);

        float activeGap = (float)typeof(Pillar).GetField("activeGap", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .GetValue(pillar);
        float topY = topPillarObject.transform.localPosition.y;
        Assert.AreEqual(botY + activeGap, topY, 0.01f);
    }

    [Test]
    public void Update_MovesPillarLeft_WhenTimeScaleIsOne()
    {
        Time.timeScale = 1f;
        pillarObject.transform.position = new Vector3(1f, 0f, 0f);

        var updateMethod = typeof(Pillar)
            .GetMethod("Update", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        Assert.IsNotNull(updateMethod, "Update method not found on Pillar");
        updateMethod.Invoke(pillar, null);

        Assert.Less(pillarObject.transform.position.x, 1f);
    }

    [Test]
    public void Update_DoesNotMovePillar_WhenTimeScaleIsZero()
    {
        Time.timeScale = 0f;
        pillarObject.transform.position = new Vector3(1f, 0f, 0f);

        var updateMethod = typeof(Pillar)
            .GetMethod("Update", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        Assert.IsNotNull(updateMethod, "Update method not found on Pillar");
        updateMethod.Invoke(pillar, null);

        Assert.AreEqual(1f, pillarObject.transform.position.x);
    }
}

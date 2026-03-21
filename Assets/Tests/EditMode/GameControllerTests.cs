using NUnit.Framework;
using UnityEngine;

public class GameControllerTests
{
    private static readonly System.Reflection.BindingFlags NonPublicInstance =
        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

    private GameObject controllerObject;
    private GameController gameController;
    private GameObject pillarObject;
    private Pillar pillarPrefab;

    [SetUp]
    public void SetUp()
    {
        if (GameController.Instance != null)
            Object.DestroyImmediate(GameController.Instance.gameObject);

        controllerObject = new GameObject();
        gameController = controllerObject.AddComponent<GameController>();

        pillarObject = new GameObject();
        pillarPrefab = pillarObject.AddComponent<Pillar>();

        // Assign pillar prefab via reflection
        var prefabField = typeof(GameController).GetField("pillarPrefab", NonPublicInstance);
        Assert.IsNotNull(prefabField, "pillarPrefab field not found on GameController");
        prefabField.SetValue(gameController, pillarPrefab);

        // Assign default spawn interval via reflection
        var intervalField = typeof(GameController).GetField("defaultSpawnInterval", NonPublicInstance);
        Assert.IsNotNull(intervalField, "defaultSpawnInterval field not found on GameController");
        intervalField.SetValue(gameController, 1.5f);

        // Invoke Awake manually
        var awakeMethod = typeof(GameController).GetMethod("Awake", NonPublicInstance);
        Assert.IsNotNull(awakeMethod, "Awake method not found on GameController");
        awakeMethod.Invoke(gameController, null);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(controllerObject);
        Object.DestroyImmediate(pillarObject);
        foreach (var pillar in Object.FindObjectsByType<Pillar>(FindObjectsSortMode.None))
        {
            Object.DestroyImmediate(pillar.gameObject);
        }
    }

    [Test]
    public void SingletonInstance_IsSetOnAwake()
    {
        Assert.AreEqual(gameController, GameController.Instance);
    }

    [Test]
    public void SpawnPillar_CreatesPillarInstance()
    {
        int initialCount = Object.FindObjectsByType<Pillar>(FindObjectsSortMode.None).Length;
        gameController.SpawnPillar();
        int newCount = Object.FindObjectsByType<Pillar>(FindObjectsSortMode.None).Length;
        Assert.AreEqual(initialCount + 1, newCount);
    }
}

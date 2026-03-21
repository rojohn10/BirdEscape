using UnityEngine;

/// <summary>
/// Controls the bird's movement, input, and collision behavior.
/// </summary>
public class Bird : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rigidBody;
    [SerializeField] private LogicScript logicScript;
    [SerializeField] private AudioClip flapSound;
    [SerializeField] private float startingSpeed = 5f;
    [SerializeField] private float deceleration = 10f;
    [SerializeField] private float rotationSpeed = 300f;

    private const float UpRotationAngle = 20f;
    private const float DownRotationAngle = -20f;
    private const float NoseDownSpeedThreshold = -1f;

    private float currentSpeed = 0f;
    private bool goingUp = false;
    private bool birdIsAlive = true;
    private bool hasStarted = false;

    /// <summary>
    /// Indicates if the bird is alive.
    /// </summary>
    public bool BirdIsAlive => birdIsAlive;

    private void Update()
    {
        if (!birdIsAlive)
            return;

        HandleInput();
        HandleRotation();
        currentSpeed -= deceleration * Time.deltaTime;
    }

    /// <summary>
    /// Handles player input for bird movement.
    /// </summary>
    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            if (!hasStarted)
            {
                hasStarted = true;
                logicScript?.HideHomeScreen();
                logicScript?.ResumeGame();
                GameController.Instance?.StartGame();
            }

            GoUp();
        }
    }

    /// <summary>
    /// Handles the bird's rotation based on its movement.
    /// </summary>
    private void HandleRotation()
    {
        if (goingUp)
        {
            if (currentSpeed < 0)
                goingUp = false;

            Quaternion targetRotation = Quaternion.Euler(0, 0, UpRotationAngle);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
        else
        {
            if (currentSpeed < NoseDownSpeedThreshold)
            {
                Quaternion targetRotation = Quaternion.Euler(0, 0, DownRotationAngle);
                transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
    }

    /// <summary>
    /// Makes the bird go up, play sound, and set velocity.
    /// </summary>
    public void GoUp()
    {
        if (!birdIsAlive || rigidBody == null)
            return;

        goingUp = true;
        if (flapSound != null)
            SoundFXManager.Instance?.PlaySoundFXClip(flapSound, transform, 1f);

        rigidBody.linearVelocity = Vector2.up * startingSpeed;
        currentSpeed = startingSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!birdIsAlive)
            return;

        logicScript?.PauseGame();
        birdIsAlive = false;
        logicScript?.GameOver();
    }
}

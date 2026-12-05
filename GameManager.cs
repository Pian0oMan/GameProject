using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Menus")]
    public GameObject startMenu;
    public GameObject gameOverMenu;

    [Header("Player References")]
    public Transform player;
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;
    public PlayerAttack playerAttack;
    public Rigidbody2D playerRb;

    [Header("Spawn Point")]
    [Tooltip("Assign an empty GameObject at the level's starting spawn position.")]
    public Transform currentSpawnPoint;

    private bool gameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        // Start at the assigned initial spawn point.
        if (currentSpawnPoint != null && player != null)
            MovePlayerToSpawn();

        if (startMenu != null)
            startMenu.SetActive(true);

        if (gameOverMenu != null)
            gameOverMenu.SetActive(false);

        SetPlayerControls(false);
        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        gameOver = false;

        if (startMenu != null)
            startMenu.SetActive(false);

        if (gameOverMenu != null)
            gameOverMenu.SetActive(false);

        SetPlayerControls(true);
        Time.timeScale = 1f;

        print("Game started!");
    }

    public void GameOver()
    {
        if (gameOver)
            return;

        gameOver = true;
        SetPlayerControls(false);

        if (gameOverMenu != null)
            gameOverMenu.SetActive(true);

        Time.timeScale = 0f;
        print("Game Over!");
    }

    public void SetCheckpoint(Transform newCheckpoint)
    {
        if (newCheckpoint == null)
            return;

        currentSpawnPoint = newCheckpoint;
        print("Checkpoint updated: " + newCheckpoint.name);
    }

    public void RestartAtCheckpoint()
    {
        if (player == null || playerHealth == null)
        {
            Debug.LogError("GameManager is missing the Player or PlayerHealth reference.");
            return;
        }

        if (currentSpawnPoint == null)
        {
            Debug.LogWarning("No spawn point assigned. Assign an InitialSpawnPoint in the Inspector.");
            return;
        }

        // Resume time before restoring player control.
        Time.timeScale = 1f;

        MovePlayerToSpawn();

        if (playerMovement != null)
            playerMovement.ResetMovementState();

        playerHealth.Respawn();

        if (gameOverMenu != null)
            gameOverMenu.SetActive(false);

        gameOver = false;
        SetPlayerControls(true);

        print("Restarted at last checkpoint!");
    }

    private void MovePlayerToSpawn()
    {
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.position = currentSpawnPoint.position;
        }
        else if (player != null)
        {
            player.position = currentSpawnPoint.position;
        }
    }

    private void SetPlayerControls(bool enabled)
    {
        if (playerMovement != null)
            playerMovement.SetControlsEnabled(enabled);

        if (playerAttack != null)
            playerAttack.SetCanAttack(enabled);
    }

    public void QuitGame()
    {
        print("Quitting game...");

        Time.timeScale = 1f;
        Application.Quit();
    }
}

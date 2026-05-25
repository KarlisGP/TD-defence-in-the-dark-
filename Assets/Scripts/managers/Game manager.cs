using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Only one of these now!
using TMPro;

public class GameManager : MonoBehaviour {
    public static GameManager instance;

    [Header("Stats")]
    public int playerLives = 20;
    private bool isGameOver = false;
    private bool allWavesFinishedSpawning = false;

    [Header("UI Panels")]
    public GameObject winPanel;
    public GameObject losePanel;
    public TextMeshProUGUI livesText;

    void Awake() {
        if (instance == null) {
            instance = this;
            Time.timeScale = 1f; // Ensure game is unfrozen on start
        } else {
            Destroy(gameObject);
        }
    }

    void Start() {
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        UpdateUI();
    }

    public void TakeDamage(int amount) {
        if (isGameOver) return;

        playerLives -= amount;
        UpdateUI();

        if (playerLives <= 0) {
            LoseGame();
        }
    }

    public void NotifyAllWavesSpawned() {
        allWavesFinishedSpawning = true;
    }

    void Update() {
        if (isGameOver) return;

        if (allWavesFinishedSpawning) {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            if (enemies.Length == 0) {
                WinGame();
            }
        }
    }
    // Add this inside your GameManager script
    public void GoToLevelSelect()
    {
        Debug.Log("Returning to Level Select...");
        Time.timeScale = 1f; // CRITICAL: Unfreeze the game
        SceneManager.LoadScene("LevelSelect"); // Make sure this matches your scene name exactly!
    }

    void WinGame() {
        isGameOver = true;
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0; 
    }

    void LoseGame() {
        isGameOver = true;
        if (losePanel != null) losePanel.SetActive(true);
        Time.timeScale = 0; 
    }

    // --- BUTTON FUNCTIONS ---

    public void RestartLevel() {
        Debug.Log("Restarting Level...");
        Time.timeScale = 1f; // Unfreeze
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu() {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); // Change to your menu scene name
    }

    void UpdateUI() {
        if (livesText != null) livesText.text = "LIVES: " + playerLives;
    }
}
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// ============================================================
//  CONCEPTS DEMONSTRATED HERE:
//  - Subscribing to GameEvents (listen, don't poll)
//  - Casting (int score → string for TMP display)
//  - GameObject.SetActive to show/hide UI panels
//  - PlayerPrefs read for high score display
// ============================================================

namespace CoinRush
{
    public class UIManager : MonoBehaviour
    {
        [Header("HUD — In-game display")]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text livesText;

        [Header("Game Over Panel")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TMP_Text   finalScoreText;
        [SerializeField] private TMP_Text   highScoreText;

        // ── LIFECYCLE ────────────────────────────────────────
        private void OnEnable()
        {
            // CONCEPT: Subscribing to events
            // UIManager just listens. It doesn't ask GameManager
            // for the score every frame (that's polling — inefficient).
            // Instead it reacts the moment the event fires.
            GameEvents.OnCoinCollected += OnCoinCollected;
            GameEvents.OnPlayerDamaged += OnPlayerDamaged;
            GameEvents.OnGameOver      += OnGameOver;
        }

        private void OnDisable()
        {
            GameEvents.OnCoinCollected -= OnCoinCollected;
            GameEvents.OnPlayerDamaged -= OnPlayerDamaged;
            GameEvents.OnGameOver      -= OnGameOver;
        }

        private void Start()
        {
            // Hide game-over panel at start
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            RefreshHUD();
        }

        // Update only the timer — it changes every frame.
        // Score and lives update only on events, not in Update().
        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsActive) return;

            // CONCEPT: CASTING — int TimeLeft to string for display.
            // int.ToString() is explicit. String interpolation ($"")
            // does this automatically but it's worth pointing out.
            if (timerText != null)
                timerText.text = $"Time: {GameManager.Instance.TimeLeft}s";
        }

        // ── HUD ──────────────────────────────────────────────
        private void RefreshHUD()
        {
            if (GameManager.Instance == null) return;

            if (scoreText != null)
                scoreText.text = $"Score: {GameManager.Instance.Score}";

            if (livesText != null)
                livesText.text = $"Lives: {GameManager.Instance.Lives}";
        }

        // ── EVENT HANDLERS ───────────────────────────────────
        // Called automatically when a coin is collected.
        // Parameter 'points' is passed through from the event.
        private void OnCoinCollected(int points)
        {
            if (scoreText != null)
                scoreText.text = $"Score: {GameManager.Instance.Score}";
        }

        private void OnPlayerDamaged(int remainingHealth)
        {
            if (livesText != null)
                livesText.text = $"Lives: {remainingHealth}";
        }

        private void OnGameOver(int finalScore)
        {
            // Show the game-over panel
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            // Display final score
            if (finalScoreText != null)
                finalScoreText.text = $"Score: {finalScore}";

            // Display high score from PlayerPrefs
            int highScore = PlayerPrefs.GetInt("HighScore", 0);
            if (highScoreText != null)
                highScoreText.text = $"Best: {highScore}";
        }

        // ── BUTTONS ──────────────────────────────────────────
        // Called by the Restart button's onClick in the Inspector.
        public void OnRestartButton()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}

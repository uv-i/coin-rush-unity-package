using System.Collections;
using UnityEngine;

// ============================================================
//  CONCEPTS DEMONSTRATED HERE:
//  - Singleton pattern (one GameManager for the whole game)
//  - Subscribing to / unsubscribing from events
//  - int & float variables (score, time, lives)
//  - Casting (float remainingTime → int for display)
//  - Coroutine (countdown timer)
//  - PlayerPrefs (persistent high score — simple save)
// ============================================================

namespace CoinRush
{
    public class GameManager : MonoBehaviour
    {
        // ── SINGLETON ────────────────────────────────────────
        // CONCEPT: Singleton
        // We want exactly ONE GameManager. The static Instance
        // lets any script reach it via GameManager.Instance
        // without needing a reference assigned in the Inspector.
        public static GameManager Instance { get; private set; }

        // ── INSPECTOR FIELDS ─────────────────────────────────
        [Header("Game Rules")]
        [SerializeField] private float roundDuration = 60f;  // seconds
        [SerializeField] private int   startingLives = 3;

        [Header("References")]
        [SerializeField] private CoinSpawner coinSpawner;
        [SerializeField] private EnemySpawner enemySpawner;

        // ── RUNTIME STATE ────────────────────────────────────
        // CONCEPT: private fields — only GameManager modifies these.
        // Other scripts READ them through the public properties below.
        private int   _score     = 0;
        private int   _lives;
        private float _timeLeft;
        private bool  _gameActive = false;

        // ── PUBLIC PROPERTIES ────────────────────────────────
        // CONCEPT: Properties — controlled read access from outside
        public int   Score    => _score;
        public int   Lives    => _lives;
        // CONCEPT: CASTING — _timeLeft is float. UI needs an int.
        // We cast here so every caller gets a clean integer.
        public int   TimeLeft => Mathf.CeilToInt(_timeLeft);
        public bool  IsActive => _gameActive;

        // ── UNITY LIFECYCLE ──────────────────────────────────
        private void Awake()
        {
            // Enforce singleton — destroy any duplicate
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnEnable()
        {
            // CONCEPT: SUBSCRIBING TO EVENTS
            // += means "call my method when this event fires".
            // We do this in OnEnable so we never miss an event
            // if this object is toggled off and back on.
            GameEvents.OnCoinCollected += HandleCoinCollected;
            GameEvents.OnPlayerDamaged += HandlePlayerDamaged;
            GameEvents.OnPlayerDied    += HandlePlayerDied;
        }

        private void OnDisable()
        {
            // CONCEPT: UNSUBSCRIBING — always unsubscribe in OnDisable
            // or OnDestroy. Forgetting causes memory leaks and crashes
            // when the event fires after this object is destroyed.
            GameEvents.OnCoinCollected -= HandleCoinCollected;
            GameEvents.OnPlayerDamaged -= HandlePlayerDamaged;
            GameEvents.OnPlayerDied    -= HandlePlayerDied;
        }

        private void Start()
        {
            StartRound();
        }

        // ── GAME FLOW ─────────────────────────────────────────
        private void StartRound()
        {
            _score     = 0;
            _lives     = startingLives;
            _timeLeft  = roundDuration;
            _gameActive = true;

            coinSpawner.BeginSpawning();
            enemySpawner.BeginSpawning();

            StartCoroutine(CountdownTimer());

            Debug.Log("[GameManager] Round started.");
        }

        // CONCEPT: COROUTINE — runs alongside the game loop.
        // yield return null means "wait one frame then continue".
        // yield return new WaitForSeconds(n) waits n seconds.
        private IEnumerator CountdownTimer()
        {
            while (_timeLeft > 0f && _gameActive)
            {
                yield return null;               // wait one frame
                _timeLeft -= Time.deltaTime;     // subtract elapsed time
            }

            if (_gameActive) EndRound();
        }

        private void EndRound()
        {
            _gameActive = false;
            _timeLeft   = 0f;

            coinSpawner.StopSpawning();
            enemySpawner.StopSpawning();

            // CONCEPT: PlayerPrefs — simple key-value persistent storage.
            // Survives closing the game. Good for high scores.
            int highScore = PlayerPrefs.GetInt("HighScore", 0);
            if (_score > highScore)
            {
                PlayerPrefs.SetInt("HighScore", _score);
                PlayerPrefs.Save();
                Debug.Log($"[GameManager] New high score: {_score}");
            }

            // Broadcast so UI and other systems know the game ended
            GameEvents.RaiseGameOver(_score);
            Debug.Log($"[GameManager] Round over. Score: {_score}");
        }

        // ── EVENT HANDLERS ───────────────────────────────────
        // These are called automatically when the events fire.
        // GameManager doesn't reach out to find coins or enemies;
        // it just reacts to what they broadcast.

        private void HandleCoinCollected(int points)
        {
            if (!_gameActive) return;
            _score += points;
            Debug.Log($"[GameManager] Score: {_score}");
        }

        private void HandlePlayerDamaged(int remainingHealth)
        {
            if (!_gameActive) return;
            _lives = remainingHealth;   // synced from PlayerHealth
            Debug.Log($"[GameManager] Lives: {_lives}");
        }

        private void HandlePlayerDied()
        {
            if (!_gameActive) return;
            EndRound();
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ============================================================
//  CONCEPTS DEMONSTRATED HERE:
//  - List<T>  — dynamic collection of active coins
//  - Coroutine with variable wait time (difficulty ramp)
//  - Instantiate / Destroy
//  - Random.Range for positions
//  - Cleaning a list of null/destroyed items
// ============================================================

namespace CoinRush
{
    public class CoinSpawner : MonoBehaviour
    {
        [Header("What to spawn")]
        // CONCEPT: Array — fixed set of possible coin types.
        // We pick randomly from this each spawn.
        [SerializeField] private GameObject[] coinPrefabs;

        [Header("Where to spawn")]
        [SerializeField] private float arenaHalfSize = 8f;  // X and Z bounds
        [SerializeField] private float spawnHeight   = 0.5f;

        [Header("Timing")]
        [SerializeField] private float initialInterval = 2f;   // seconds between spawns
        [SerializeField] private float minimumInterval = 0.5f;  // fastest it can get
        [SerializeField] private float difficultyRamp  = 0.05f; // reduction per spawn

        [Header("Limits")]
        [SerializeField] private int maxCoinsAtOnce = 15;

        // ── COLLECTION ───────────────────────────────────────
        // CONCEPT: List<GameObject>
        // Unlike an array, a List can grow and shrink at runtime.
        // We track every spawned coin so we can:
        //   1. Check the count before spawning more
        //   2. Clean up destroyed entries
        //   3. Destroy all remaining coins when the round ends
        private List<GameObject> _activeCoins = new List<GameObject>();

        private float   _currentInterval;
        private bool    _spawning = false;
        private Coroutine _spawnRoutine;

        // ── PUBLIC API ───────────────────────────────────────
        public void BeginSpawning()
        {
            _currentInterval = initialInterval;
            _spawning        = true;
            _spawnRoutine    = StartCoroutine(SpawnLoop());
        }

        public void StopSpawning()
        {
            _spawning = false;
            if (_spawnRoutine != null) StopCoroutine(_spawnRoutine);

            // Clean up all remaining coins
            foreach (GameObject coin in _activeCoins)
            {
                if (coin != null) Destroy(coin);
            }
            _activeCoins.Clear();   // empty the list
        }

        // ── COROUTINE ────────────────────────────────────────
        private IEnumerator SpawnLoop()
        {
            while (_spawning)
            {
                // CONCEPT: Remove null entries first.
                // When a coin is collected, it calls Destroy() on itself.
                // Destroy doesn't remove it from our list immediately —
                // the slot becomes null. We clean those up here.
                _activeCoins.RemoveAll(c => c == null);

                // Only spawn if under the limit
                if (_activeCoins.Count < maxCoinsAtOnce)
                {
                    SpawnOneCoin();
                }

                // Wait before next spawn
                yield return new WaitForSeconds(_currentInterval);

                // CONCEPT: Difficulty ramp — reduce interval each cycle
                // Mathf.Max ensures we never go below the minimum
                _currentInterval = Mathf.Max(
                    minimumInterval,
                    _currentInterval - difficultyRamp
                );
            }
        }

        private void SpawnOneCoin()
        {
            if (coinPrefabs.Length == 0) return;

            // CONCEPT: CASTING — Random.Range returns float.
            // Array index needs int, so we cast.
            int prefabIndex = Random.Range(0, coinPrefabs.Length);
            GameObject prefab = coinPrefabs[prefabIndex];

            // Pick a random position inside the arena
            float x = Random.Range(-arenaHalfSize, arenaHalfSize);
            float z = Random.Range(-arenaHalfSize, arenaHalfSize);
            Vector3 spawnPos = new Vector3(x, spawnHeight, z);

            // CONCEPT: Instantiate — create a clone of the prefab
            GameObject coin = Instantiate(prefab, spawnPos, Quaternion.identity);

            // Track it in our collection
            _activeCoins.Add(coin);

            Debug.Log($"[CoinSpawner] Spawned coin. Active: {_activeCoins.Count}");
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ============================================================
//  CONCEPTS DEMONSTRATED HERE:
//  - List<T> for enemy tracking (same idea as CoinSpawner)
//  - Spawning from arena edges (not centre) — show why math matters
//  - Coroutine: initial delay before enemies appear (grace period)
// ============================================================

namespace CoinRush
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] private GameObject[] enemyPrefabs;

        [Header("Arena")]
        [SerializeField] private float arenaHalfSize = 8f;

        [Header("Timing")]
        [SerializeField] private float gracePeriod    = 5f;  // seconds before first enemy
        [SerializeField] private float spawnInterval  = 4f;

        [Header("Limits")]
        [SerializeField] private int maxEnemies = 6;

        // CONCEPT: List<GameObject> — same pattern as CoinSpawner.
        // Teaching moment: notice how the same data structure solves
        // the same problem in a different part of the game.
        private List<GameObject> _activeEnemies = new List<GameObject>();

        private bool      _spawning = false;
        private Coroutine _spawnRoutine;

        public void BeginSpawning()
        {
            _spawning     = true;
            _spawnRoutine = StartCoroutine(SpawnLoop());
        }

        public void StopSpawning()
        {
            _spawning = false;
            if (_spawnRoutine != null) StopCoroutine(_spawnRoutine);

            foreach (GameObject e in _activeEnemies)
            {
                if (e != null) Destroy(e);
            }
            _activeEnemies.Clear();
        }

        private IEnumerator SpawnLoop()
        {
            // Grace period — let the player settle in first
            yield return new WaitForSeconds(gracePeriod);

            while (_spawning)
            {
                _activeEnemies.RemoveAll(e => e == null);

                if (_activeEnemies.Count < maxEnemies)
                {
                    SpawnOneEnemy();
                }

                yield return new WaitForSeconds(spawnInterval);
            }
        }

        private void SpawnOneEnemy()
        {
            if (enemyPrefabs.Length == 0) return;

            int index  = Random.Range(0, enemyPrefabs.Length);

            // Spawn on the EDGE of the arena, not randomly inside.
            // Pick one of the four edges, then a random point along it.
            Vector3 spawnPos = GetEdgePosition();

            GameObject enemy = Instantiate(enemyPrefabs[index], spawnPos, Quaternion.identity);
            _activeEnemies.Add(enemy);

            Debug.Log($"[EnemySpawner] Spawned enemy. Active: {_activeEnemies.Count}");
        }

        private Vector3 GetEdgePosition()
        {
            // CONCEPT: CASTING — Random.Range(0,4) returns int.
            // We use a switch on that int to pick an edge.
            int edge = Random.Range(0, 4);
            float size = arenaHalfSize;

            switch (edge)
            {
                case 0: return new Vector3( size,             0, Random.Range(-size, size)); // Right
                case 1: return new Vector3(-size,             0, Random.Range(-size, size)); // Left
                case 2: return new Vector3(Random.Range(-size, size), 0,  size);             // Top
                default:return new Vector3(Random.Range(-size, size), 0, -size);             // Bottom
            }
        }
    }
}

using System.Collections;
using UnityEngine;

// ============================================================
//  CONCEPTS DEMONSTRATED HERE:
//  - Implementing an interface (ICollectable)
//  - SerializeField / variables
//  - float math with Time.deltaTime and Mathf.Sin
//  - Casting (float to int via Mathf.RoundToInt)
//  - Raising a C# event (GameEvents.OnCoinCollected)
//  - Coroutine for timed auto-despawn
// ============================================================

namespace CoinRush
{
    public class Coin : MonoBehaviour, ICollectable
    {
        [SerializeField] private CoinData data;

        private Vector3 _startPosition;
        private bool    _collected = false;

        private void Start()
        {
            if (data == null)
            {
                Debug.LogError("[Coin] No CoinData assigned!", this);
                return;
            }

            _startPosition = transform.position;

            // Apply colour from ScriptableObject (URP _BaseColor)
            var rend = GetComponent<Renderer>();
            if (rend != null)
            {
                var mat = new Material(rend.sharedMaterial);
                mat.SetColor("_BaseColor", data.coinColor);
                rend.material = mat;
            }

            StartCoroutine(AutoDespawn());
        }

        private void Update()
        {
            if (_collected || data == null) return;

            // Rotate around Y axis
            transform.Rotate(Vector3.up, data.rotateSpeed * Time.deltaTime);

            // Bob using Mathf.Sin — oscillates smoothly between -1 and +1
            float bobOffset    = Mathf.Sin(Time.time * data.bobSpeed) * data.bobHeight;
            transform.position = _startPosition + Vector3.up * bobOffset;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
                OnCollected();
        }

        // ── ICollectable ────────────────────────────────────
        public int GetPointValue()
        {
            return data != null ? data.pointValue : 0;
        }

        public void OnCollected()
        {
            if (_collected) return;
            _collected = true;

            // CONCEPT: EVENT — broadcast without knowing who listens
            GameEvents.RaiseCoinCollected(GetPointValue());
            Destroy(gameObject);
        }

        // ── COROUTINE ───────────────────────────────────────
        private IEnumerator AutoDespawn()
        {
            yield return new WaitForSeconds(data.lifetime);

            if (!_collected)
            {
                // CONCEPT: CASTING — float lifetime displayed as int
                Debug.Log($"[Coin] Despawned after {Mathf.RoundToInt(data.lifetime)}s");
                Destroy(gameObject);
            }
        }
    }
}

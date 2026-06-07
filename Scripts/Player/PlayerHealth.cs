using System.Collections;
using UnityEngine;

// ============================================================
//  CONCEPTS DEMONSTRATED HERE:
//  - Implementing IDamageable interface
//  - Properties with { get; private set; }
//  - Raising events via GameEvents
//  - Coroutine for invincibility frames
//  - bool flag to guard against multiple triggers
// ============================================================

namespace CoinRush
{
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        [Header("Health")]
        [SerializeField] private int maxHealth = 3;

        [Header("Invincibility")]
        // After taking damage the player is briefly invincible.
        // This prevents one enemy touch from removing all health instantly.
        [SerializeField] private float invincibilityDuration = 1.5f;

        // ── INTERFACE PROPERTY ───────────────────────────────
        // IDamageable requires a CurrentHealth property.
        // { get; private set; } means: anyone can READ it,
        // only THIS class can WRITE it.
        public int CurrentHealth { get; private set; }

        private bool _isInvincible = false;
        private bool _isDead       = false;

        private void Start()
        {
            CurrentHealth = maxHealth;
        }

        // ── INTERFACE METHODS ────────────────────────────────
        // These implement the IDamageable contract.
        // The enemy calls TakeDamage() — it doesn't need to know
        // anything else about the player.

        public void TakeDamage(int amount)
        {
            // Guards — ignore damage if invincible or already dead
            if (_isInvincible || _isDead) return;

            CurrentHealth -= amount;
            Debug.Log($"[PlayerHealth] Took {amount} damage. Health: {CurrentHealth}");

            if (CurrentHealth <= 0)
            {
                CurrentHealth = 0;
                Die();
            }
            else
            {
                // Broadcast the new health value to all listeners
                GameEvents.RaisePlayerDamaged(CurrentHealth);

                // Start invincibility frames
                StartCoroutine(InvincibilityFrames());
            }
        }

        public void Die()
        {
            if (_isDead) return;
            _isDead = true;

            Debug.Log("[PlayerHealth] Player died.");
            GameEvents.RaisePlayerDied();

            // Disable movement — get the controller and turn it off
            var controller = GetComponent<PlayerController>();
            if (controller != null) controller.enabled = false;
        }

        // ── COROUTINE ────────────────────────────────────────
        // CONCEPT: Coroutine for a timed state.
        // We set a flag, wait, then clear the flag.
        // The Update loop or physics callbacks check the flag each frame.
        private IEnumerator InvincibilityFrames()
        {
            _isInvincible = true;

            // Optional: visual flash to show invincibility
            var rend = GetComponentInChildren<Renderer>();
            if (rend != null)
            {
                float elapsed = 0f;
                while (elapsed < invincibilityDuration)
                {
                    rend.enabled = !rend.enabled;   // toggle visibility
                    yield return new WaitForSeconds(0.15f);
                    elapsed += 0.15f;
                }
                rend.enabled = true;
            }
            else
            {
                yield return new WaitForSeconds(invincibilityDuration);
            }

            _isInvincible = false;
        }
    }
}

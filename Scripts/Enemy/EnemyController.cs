using UnityEngine;

// ============================================================
//  CONCEPTS DEMONSTRATED HERE:
//  - ENUM (EnemyType) used as a state machine
//  - ScriptableObject for configuration (EnemyData)
//  - GetComponent via INTERFACE (IDamageable)
//  - switch statement on enum value
//  - Time.time for cooldown logic
// ============================================================

namespace CoinRush
{
    public class EnemyController : MonoBehaviour
    {
        // ── SCRIPTABLEOBJECT CONFIG ──────────────────────────
        [SerializeField] private EnemyData data;

        // ── RUNTIME ──────────────────────────────────────────
        private Transform _playerTransform;

        // CONCEPT: ENUM used as current state.
        // EnemyType is defined in EnemyData.cs — same namespace,
        // so we can use it here directly.
        private EnemyType _state;

        private Vector3 _patrolTarget;

        // Damage cooldown — prevents hitting player every frame
        private float _lastDamageTime  = -999f;
        private const float DAMAGE_COOLDOWN = 0.5f;

        // ── LIFECYCLE ────────────────────────────────────────
        private void Start()
        {
            if (data == null)
            {
                Debug.LogError("[EnemyController] No EnemyData assigned!", this);
                enabled = false;
                return;
            }

            // Copy starting state from ScriptableObject
            _state = data.type;

            // Apply colour (URP uses _BaseColor)
            var rend = GetComponent<Renderer>();
            if (rend != null)
            {
                var mat = new Material(rend.sharedMaterial);
                mat.SetColor("_BaseColor", data.bodyColor);
                rend.material = mat;
            }

            // Find player by tag
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                _playerTransform = playerObj.transform;

            PickNewPatrolTarget();
        }

        private void Update()
        {
            if (_playerTransform == null || data == null) return;

            // CONCEPT: ENUM SWITCH — clean, readable state machine.
            // Adding a new state = adding one new case, nothing else.
            switch (_state)
            {
                case EnemyType.Patrol:
                    UpdatePatrol();
                    CheckForPlayer();
                    break;

                case EnemyType.Chaser:
                    UpdateChase();
                    break;
            }
        }

        // ── PATROL ───────────────────────────────────────────
        private void UpdatePatrol()
        {
            MoveToward(_patrolTarget, data.moveSpeed * 0.6f);

            if (Vector3.Distance(transform.position, _patrolTarget) < 0.5f)
                PickNewPatrolTarget();
        }

        private void PickNewPatrolTarget()
        {
            Vector2 rand = Random.insideUnitCircle * data.patrolRadius;
            _patrolTarget = transform.position + new Vector3(rand.x, 0f, rand.y);
        }

        private void CheckForPlayer()
        {
            float dist = Vector3.Distance(transform.position, _playerTransform.position);
            if (dist <= data.chaseRange)
            {
                // CONCEPT: changing state — one line, behaviour changes instantly
                _state = EnemyType.Chaser;
                Debug.Log($"[Enemy] {data.enemyName} spotted player!");
            }
        }

        // ── CHASE ────────────────────────────────────────────
        private void UpdateChase()
        {
            MoveToward(_playerTransform.position, data.moveSpeed);
        }

        // ── SHARED MOVEMENT ──────────────────────────────────
        private void MoveToward(Vector3 target, float speed)
        {
            Vector3 dir = (target - transform.position);
            dir.y = 0f;

            if (dir.sqrMagnitude < 0.01f) return;

            dir.Normalize();
            transform.position += dir * speed * Time.deltaTime;
            transform.forward   = dir;
        }

        // ── DAMAGE ON CONTACT ────────────────────────────────
        private void OnCollisionStay(Collision collision)
        {
            if (Time.time - _lastDamageTime < DAMAGE_COOLDOWN) return;

            // CONCEPT: GetComponent via INTERFACE
            // We ask the other object "are you IDamageable?"
            // Works on Player, future destructibles — anything that implements it.
            IDamageable target = collision.gameObject.GetComponent<IDamageable>();
            if (target != null)
            {
                target.TakeDamage(data.damageOnContact);
                _lastDamageTime = Time.time;
            }
        }
    }
}

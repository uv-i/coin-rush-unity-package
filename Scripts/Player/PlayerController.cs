using UnityEngine;

// ============================================================
//  CONCEPTS DEMONSTRATED HERE:
//  - Variables: float speed, Vector3 movement direction
//  - SerializeField vs public
//  - Time.deltaTime / Time.fixedDeltaTime — frame-rate independence
//  - GetComponent<T>() cached in Awake (performance tip)
//  - FixedUpdate for physics, LateUpdate for camera
// ============================================================

namespace CoinRush
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 6f;

        [Header("Camera")]
        [SerializeField] private Transform cameraRig;

        // CONCEPT: Cache GetComponent in Awake — never call it every frame
        private Rigidbody _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.freezeRotation = true;
        }

        // CONCEPT: FixedUpdate — runs at fixed physics timestep (50/s default)
        // Always move Rigidbodies here, not in Update
        private void FixedUpdate()
        {
            Move();
        }

        // CONCEPT: LateUpdate — runs after all Updates every frame
        // Camera follow goes here so it always sees the final player position
        private void LateUpdate()
        {
            if (cameraRig != null)
                cameraRig.position = transform.position;
        }

        private void Move()
        {
            // GetAxisRaw returns exactly -1, 0 or 1 — no smoothing
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");

            Vector3 direction = new Vector3(h, 0f, v);

            if (direction.magnitude > 0f)
            {
                // Normalize keeps diagonal speed equal to cardinal speed
                direction.Normalize();

                // Face movement direction smoothly
                Quaternion targetRot = Quaternion.LookRotation(direction);
                transform.rotation   = Quaternion.Slerp(
                    transform.rotation, targetRot, 15f * Time.fixedDeltaTime);
            }

            // Unity 6: use linearVelocity (renamed from velocity)
            // Preserve Y so gravity still works
            _rb.linearVelocity = new Vector3(
                direction.x * moveSpeed,
                _rb.linearVelocity.y,
                direction.z * moveSpeed);
        }
    }
}

// ============================================================
//  CONCEPT: INTERFACE (second example)
//  Both the Player AND enemies can be damaged.
//  Instead of duplicating damage code, we share one interface.
//  Anything with IDamageable can be hit — the caller doesn't
//  need to know if it's a player or an enemy.
// ============================================================

namespace CoinRush
{
    public interface IDamageable
    {
        // Current health — read-only from outside
        int CurrentHealth { get; }

        // Apply damage; negative values would heal (not used here)
        void TakeDamage(int amount);

        // Called once when health reaches zero
        void Die();
    }
}

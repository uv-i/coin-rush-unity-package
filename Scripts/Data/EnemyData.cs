using UnityEngine;

// ============================================================
//  CONCEPT: SCRIPTABLEOBJECT + ENUM
//  EnemyType is defined here alongside the data that uses it.
//  EnemyController uses the same enum to drive its state machine.
// ============================================================

namespace CoinRush
{
    public enum EnemyType
    {
        Patrol,   // walks a fixed path, ignores player unless close
        Chaser    // locks onto player and follows them
    }

    [CreateAssetMenu(menuName = "CoinRush/Enemy Data", fileName = "EnemyData")]
    public class EnemyData : ScriptableObject
    {
        [Header("Identity")]
        public string    enemyName       = "Guard";
        public EnemyType type            = EnemyType.Patrol;

        [Header("Stats")]
        public int       damageOnContact = 1;
        public float     moveSpeed       = 2f;
        public float     chaseRange      = 6f;
        public float     patrolRadius    = 4f;

        [Header("Visuals")]
        public Color     bodyColor       = Color.red;
    }
}

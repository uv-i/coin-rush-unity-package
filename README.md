# Coin Rush — C# Teaching Demo
### Unity 6.3 + URP · 3D Top-Down Collector

A complete Unity package built to teach C# fundamentals in a 2-hour live session.
Every script is annotated with the concept it demonstrates.

---

## Import steps

1. **Window → Package Manager → + → Add package from disk** → select this `package.json`
2. **CoinRush → 2. Create Default ScriptableObjects** (creates CoinData + EnemyData assets)
3. Open a new scene → **CoinRush → 1. Build Scene**
4. Create Coin prefab (Cylinder + `Coin.cs` + trigger collider + assign CoinData)
5. Create Enemy prefab (Sphere + `EnemyController.cs` + assign EnemyData)
6. Assign prefabs to CoinSpawner and EnemySpawner in the Inspector
7. Build a Canvas with TMP Text fields and wire UIManager
8. Press Play

## Concepts covered

| File | Concept |
|------|---------|
| `ICollectable.cs` / `IDamageable.cs` | Interface |
| `CoinData.cs` / `EnemyData.cs` | ScriptableObject |
| `EnemyData.cs` / `EnemyController.cs` | Enum + switch state machine |
| `GameEvents.cs` | C# events + delegates (observer pattern) |
| `GameManager.cs` | Singleton, properties, coroutine, event subscription |
| `CoinSpawner.cs` / `EnemySpawner.cs` | List<T>, coroutine, Instantiate |
| `Coin.cs` | Interface implementation, coroutine, event raising |
| `PlayerHealth.cs` | Interface implementation, property, invincibility coroutine |
| `PlayerController.cs` | Variables, Time.deltaTime, Rigidbody |
| `UIManager.cs` | Event subscription, casting, PlayerPrefs |

## Session order (2 hours)

1. Play the game (5 min)
2. Variables + SerializeField (10 min)
3. ScriptableObject (10 min)
4. Interface (10 min)
5. Events (15 min)
6. Collections — List<T> (10 min)
7. Casting (10 min)
8. Enum (15 min)
9. Coroutine (15 min)
10. Singleton + Properties (10 min)
11. Challenge round (10 min)

See `CoinRush_InstructorGuide.html` for full talking points per section.

## Requirements

- Unity 6000.0+
- Universal Render Pipeline (URP)
- TextMeshPro (included with Unity)

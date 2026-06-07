#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.IO;

// ============================================================
//  SceneBootstrapper — Editor utility.
//  Now that CoinRush.Editor.asmdef references CoinRush.Runtime,
//  we can use runtime types directly — no reflection needed.
//
//  Menu: CoinRush → 1. Build Scene
//        CoinRush → 2. Create Default ScriptableObjects
// ============================================================

namespace CoinRush.Editor
{
    public static class SceneBootstrapper
    {
        [MenuItem("CoinRush/1. Build Scene")]
        public static void BuildScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.GetActiveScene();
            foreach (var root in scene.GetRootGameObjects())
                Object.DestroyImmediate(root);

            Debug.Log("[CoinRush] Building scene...");

            // ── Lighting ──────────────────────────────────────
            var sunGO = new GameObject("Directional Light");
            var sun   = sunGO.AddComponent<Light>();
            sun.type      = LightType.Directional;
            sun.intensity = 1.2f;
            sun.color     = new Color(1f, 0.95f, 0.85f);
            sunGO.transform.rotation = Quaternion.Euler(45f, -30f, 0f);

            // ── Arena ─────────────────────────────────────────
            var arenaGO = new GameObject("Arena");
            arenaGO.AddComponent<ArenaBuilder>();

            // ── Camera rig ────────────────────────────────────
            var camRig = new GameObject("CameraRig");

            var camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            camGO.AddComponent<Camera>();
            camGO.AddComponent<AudioListener>();
            camGO.transform.SetParent(camRig.transform);
            camGO.transform.localPosition = new Vector3(0f, 14f, -7f);
            camGO.transform.localRotation = Quaternion.Euler(60f, 0f, 0f);

            // ── Player ────────────────────────────────────────
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag  = "Player";
            player.transform.position = Vector3.up;
            SetURPColor(player, new Color(0.2f, 0.6f, 1f));

            // Coin pickup trigger child
            var pickupGO          = new GameObject("CoinPickupRadius");
            pickupGO.transform.SetParent(player.transform);
            pickupGO.transform.localPosition = Vector3.zero;
            var pickupCol         = pickupGO.AddComponent<SphereCollider>();
            pickupCol.isTrigger   = true;
            pickupCol.radius      = 0.8f;

            var rb                = player.AddComponent<Rigidbody>();
            rb.freezeRotation     = true;

            var ctrl              = player.AddComponent<PlayerController>();
            // Wire cameraRig via SerializedObject so Undo/Prefab system knows
            var ctrlSO            = new SerializedObject(ctrl);
            ctrlSO.FindProperty("cameraRig").objectReferenceValue = camRig.transform;
            ctrlSO.ApplyModifiedPropertiesWithoutUndo();

            player.AddComponent<PlayerHealth>();

            // ── Managers ──────────────────────────────────────
            var managers = new GameObject("Managers");

            var gmGO = new GameObject("GameManager"); gmGO.transform.SetParent(managers.transform);
            var gm   = gmGO.AddComponent<GameManager>();

            var csGO = new GameObject("CoinSpawner");  csGO.transform.SetParent(managers.transform);
            var cs   = csGO.AddComponent<CoinSpawner>();

            var esGO = new GameObject("EnemySpawner"); esGO.transform.SetParent(managers.transform);
            var es   = esGO.AddComponent<EnemySpawner>();

            var gmSO = new SerializedObject(gm);
            gmSO.FindProperty("coinSpawner").objectReferenceValue  = cs;
            gmSO.FindProperty("enemySpawner").objectReferenceValue = es;
            gmSO.ApplyModifiedPropertiesWithoutUndo();

            // ── Canvas ────────────────────────────────────────
            var canvasGO = new GameObject("Canvas"); canvasGO.transform.SetParent(managers.transform);
            var canvas   = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();
            canvasGO.AddComponent<UIManager>();

            var evGO = new GameObject("EventSystem"); evGO.transform.SetParent(managers.transform);
            evGO.AddComponent<EventSystem>();
            evGO.AddComponent<StandaloneInputModule>();

            EditorSceneManager.MarkSceneDirty(scene);

            Debug.Log("[CoinRush] Scene built!\n" +
                      "Next steps:\n" +
                      "1. CoinRush > 2. Create Default ScriptableObjects\n" +
                      "2. Create Coin prefab: Cylinder + Coin.cs + Trigger SphereCollider + assign CoinData\n" +
                      "3. Create Enemy prefab: Sphere + EnemyController.cs + assign EnemyData\n" +
                      "4. Assign prefabs to CoinSpawner & EnemySpawner in the Inspector\n" +
                      "5. Add TMP Text fields to the Canvas and wire UIManager\n" +
                      "6. Press Play!");
        }

        [MenuItem("CoinRush/2. Create Default ScriptableObjects")]
        public static void CreateDefaultAssets()
        {
            string dir = "Assets/CoinRush/Data";
            Directory.CreateDirectory(dir);

            // Gold Coin
            var gold          = ScriptableObject.CreateInstance<CoinData>();
            gold.coinName     = "Gold Coin";
            gold.pointValue   = 10;
            gold.coinColor    = Color.yellow;
            gold.rotateSpeed  = 90f;
            gold.bobHeight    = 0.25f;
            gold.bobSpeed     = 2f;
            gold.lifetime     = 12f;
            AssetDatabase.CreateAsset(gold, $"{dir}/GoldCoin.asset");

            // Silver Coin
            var silver        = ScriptableObject.CreateInstance<CoinData>();
            silver.coinName   = "Silver Coin";
            silver.pointValue = 5;
            silver.coinColor  = Color.gray;
            silver.rotateSpeed = 120f;
            silver.bobHeight  = 0.15f;
            silver.bobSpeed   = 3f;
            silver.lifetime   = 8f;
            AssetDatabase.CreateAsset(silver, $"{dir}/SilverCoin.asset");

            // Patrol Enemy
            var patrol              = ScriptableObject.CreateInstance<EnemyData>();
            patrol.enemyName        = "Guard";
            patrol.type             = EnemyType.Patrol;
            patrol.moveSpeed        = 2f;
            patrol.damageOnContact  = 1;
            patrol.patrolRadius     = 4f;
            patrol.chaseRange       = 5f;
            patrol.bodyColor        = new Color(0.8f, 0.2f, 0.2f);
            AssetDatabase.CreateAsset(patrol, $"{dir}/PatrolEnemy.asset");

            // Chaser Enemy
            var chaser              = ScriptableObject.CreateInstance<EnemyData>();
            chaser.enemyName        = "Chaser";
            chaser.type             = EnemyType.Chaser;
            chaser.moveSpeed        = 3.5f;
            chaser.damageOnContact  = 1;
            chaser.patrolRadius     = 3f;
            chaser.chaseRange       = 10f;
            chaser.bodyColor        = new Color(1f, 0.4f, 0f);
            AssetDatabase.CreateAsset(chaser, $"{dir}/ChaserEnemy.asset");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.FocusProjectWindow();
            Debug.Log("[CoinRush] Created assets in Assets/CoinRush/Data/");
        }

        private static void SetURPColor(GameObject go, Color color)
        {
            var rend = go.GetComponent<Renderer>();
            if (rend == null) return;
            var mat = new Material(rend.sharedMaterial);
            mat.SetColor("_BaseColor", color);
            rend.sharedMaterial = mat;
        }
    }
}
#endif

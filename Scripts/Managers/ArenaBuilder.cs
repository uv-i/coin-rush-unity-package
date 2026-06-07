using UnityEngine;

// ============================================================
//  ArenaBuilder — creates the floor and walls at runtime.
//  This means you don't need to manually place geometry.
//
//  CONCEPTS DEMONSTRATED HERE:
//  - for loop to create 4 walls
//  - Primitive creation with GameObject.CreatePrimitive
//  - Material / URP color setup
//  - Array indexing
// ============================================================

namespace CoinRush
{
    public class ArenaBuilder : MonoBehaviour
    {
        [Header("Dimensions")]
        [SerializeField] private float halfSize    = 9f;   // half-width of arena
        [SerializeField] private float wallHeight  = 2f;
        [SerializeField] private float wallThickness = 0.5f;

        [Header("Colors (URP)")]
        [SerializeField] private Color floorColor = new Color(0.15f, 0.15f, 0.18f);
        [SerializeField] private Color wallColor  = new Color(0.25f, 0.25f, 0.30f);

        private void Awake()
        {
            BuildFloor();
            BuildWalls();
        }

        private void BuildFloor()
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Arena_Floor";
            floor.transform.SetParent(transform);
            floor.transform.localPosition = Vector3.zero;

            // Plane is 10 units by default, scale to fit
            float scale = (halfSize * 2f) / 10f;
            floor.transform.localScale = new Vector3(scale, 1f, scale);

            SetColor(floor, floorColor);
        }

        private void BuildWalls()
        {
            // CONCEPT: ARRAY of wall definitions
            // Each entry: (position, scale) — for loop creates all 4.
            Vector3[] positions = new Vector3[]
            {
                new Vector3( halfSize + wallThickness * 0.5f, wallHeight * 0.5f, 0f),  // Right
                new Vector3(-halfSize - wallThickness * 0.5f, wallHeight * 0.5f, 0f),  // Left
                new Vector3(0f, wallHeight * 0.5f,  halfSize + wallThickness * 0.5f),  // Front
                new Vector3(0f, wallHeight * 0.5f, -halfSize - wallThickness * 0.5f),  // Back
            };

            Vector3[] scales = new Vector3[]
            {
                new Vector3(wallThickness, wallHeight, halfSize * 2f + wallThickness * 2f),
                new Vector3(wallThickness, wallHeight, halfSize * 2f + wallThickness * 2f),
                new Vector3(halfSize * 2f + wallThickness * 2f, wallHeight, wallThickness),
                new Vector3(halfSize * 2f + wallThickness * 2f, wallHeight, wallThickness),
            };

            string[] names = { "Wall_Right", "Wall_Left", "Wall_Front", "Wall_Back" };

            // CONCEPT: for loop with array index
            for (int i = 0; i < 4; i++)
            {
                GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = names[i];
                wall.transform.SetParent(transform);
                wall.transform.localPosition = positions[i];
                wall.transform.localScale    = scales[i];
                SetColor(wall, wallColor);
            }
        }

        // Sets the _BaseColor on a URP material
        private void SetColor(GameObject obj, Color color)
        {
            var rend = obj.GetComponent<Renderer>();
            if (rend == null) return;

            // Create a unique material instance so each object has its own color
            Material mat = new Material(rend.sharedMaterial);
            mat.SetColor("_BaseColor", color);
            rend.material = mat;
        }
    }
}

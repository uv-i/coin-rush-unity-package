using UnityEngine;

// ============================================================
//  CONCEPT: SCRIPTABLEOBJECT
//  A ScriptableObject is a DATA CONTAINER that lives as an
//  asset in your Project — not on a GameObject in the scene.
//
//  WHY: If we hardcode coin values in the Coin script,
//  changing them means editing code. With a ScriptableObject
//  you just change the asset. You can swap "Easy Coin" for
//  "Hard Coin" without touching a single script.
//
//  HOW TO CREATE:
//  Right-click in Project → Create → CoinRush → Coin Data
// ============================================================

namespace CoinRush
{
    [CreateAssetMenu(menuName = "CoinRush/Coin Data", fileName = "CoinData")]
    public class CoinData : ScriptableObject
    {
        [Header("Identity")]
        public string coinName = "Gold Coin";

        [Header("Points")]
        // CONCEPT: int — whole numbers, good for scores
        public int pointValue = 10;

        [Header("Visuals")]
        public Color coinColor = Color.yellow;

        // CONCEPT: float — decimal numbers, used for time/speed
        public float rotateSpeed = 90f;     // degrees per second
        public float bobHeight   = 0.25f;   // metres up and down
        public float bobSpeed    = 2f;      // bobs per second

        [Header("Lifetime")]
        // How many seconds before this coin despawns on its own
        public float lifetime = 15f;
    }
}

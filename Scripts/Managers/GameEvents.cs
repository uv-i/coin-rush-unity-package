using System;

// ============================================================
//  CONCEPT: C# EVENTS & DELEGATES
//
//  An event is like a radio broadcast. The broadcaster (sender)
//  doesn't know who's listening. The listeners tune in.
//
//  WITHOUT events: Coin → finds GameManager → calls AddScore()
//  Problem: Coin must know GameManager exists. Tight coupling.
//
//  WITH events:    Coin → broadcasts "coin collected"
//                  GameManager listens and updates score
//                  UIManager  listens and refreshes display
//                  AudioManager listens and plays sound
//  Each listener is independent. Coin knows nothing about them.
//
//  This is the Observer pattern — one of the most used in games.
// ============================================================

namespace CoinRush
{
    public static class GameEvents
    {
        // CONCEPT: event + Action<T>
        // Action<int> means "a method that takes one int parameter".
        // 'event' keyword means only this class can invoke/raise it.
        // Anyone can subscribe (+=) or unsubscribe (-=).

        // Fired when a coin is collected; carries the point value
        public static event Action<int>  OnCoinCollected;

        // Fired when the player takes damage; carries remaining health
        public static event Action<int>  OnPlayerDamaged;

        // Fired when the player dies
        public static event Action       OnPlayerDied;

        // Fired when the round ends (timer hits zero)
        public static event Action<int>  OnGameOver;   // carries final score

        // ── Raise helpers ────────────────────────────────────
        // We wrap the invocation in a null-check because if nobody
        // is subscribed, calling the event directly crashes.
        // The ?. (null-conditional) operator does this cleanly.

        public static void RaiseCoinCollected(int points) =>
            OnCoinCollected?.Invoke(points);

        public static void RaisePlayerDamaged(int remaining) =>
            OnPlayerDamaged?.Invoke(remaining);

        public static void RaisePlayerDied() =>
            OnPlayerDied?.Invoke();

        public static void RaiseGameOver(int finalScore) =>
            OnGameOver?.Invoke(finalScore);
    }
}

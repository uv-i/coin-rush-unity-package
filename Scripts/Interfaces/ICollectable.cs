// ============================================================
//  CONCEPT: INTERFACE
//  An interface is a CONTRACT. Any class that implements
//  ICollectable PROMISES to have these two methods.
//  This lets the player collect coins, gems, power-ups —
//  anything — through ONE shared interface.
// ============================================================

namespace CoinRush
{
    public interface ICollectable
    {
        // How many points does collecting this give?
        int GetPointValue();

        // Called the moment the player touches it.
        void OnCollected();
    }
}

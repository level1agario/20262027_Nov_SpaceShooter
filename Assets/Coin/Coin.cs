using UnityEngine;

public sealed class Coin : MonoBehaviour
{
    private const int PickupValue = 10;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        PlayerWallet wallet = other.GetComponentInParent<PlayerWallet>();
        if (wallet == null)
            return;

        GameAudio.PlayCoinPickup();
        collected = true;
        wallet.AddCoins(PickupValue);
        
        Destroy(gameObject);
    }
}
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class PlayerShipAppearance : MonoBehaviour
{
    [SerializeField] private Sprite goldShipSprite;
    [SerializeField] private Sprite silverShipSprite;
    [SerializeField] private Sprite diamondShipSprite;

    private void Awake()
    {
        Sprite equippedSprite = CoinWallet.EquippedSkin switch
        {
            ShipSkin.Gold => goldShipSprite,
            ShipSkin.Silver => silverShipSprite,
            ShipSkin.Diamond => diamondShipSprite,
            _ => null
        };

        if (equippedSprite != null)
            GetComponent<SpriteRenderer>().sprite = equippedSprite;
    }
}

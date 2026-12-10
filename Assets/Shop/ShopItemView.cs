using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class ShopItemView : MonoBehaviour
{
    [SerializeField] private ShipSkin skin;
    [SerializeField] private Button buyButton;
    [SerializeField] private Button equipButton;
    [SerializeField] private TMP_Text equipButtonLabel;
    [SerializeField] private TMP_Text priceText;

    private ShopMenu shopMenu;

    public void Initialize(ShopMenu menu)
    {
        shopMenu = menu;
        buyButton.onClick.AddListener(Buy);
        equipButton.onClick.AddListener(ToggleEquip);
    }

    public void Refresh(int balance, ShipSkin equippedSkin)
    {
        int price = CoinWallet.GetPrice(skin);
        bool owned = CoinWallet.Owns(skin);
        bool equipped = equippedSkin == skin;

        priceText.text = price.ToString();
        buyButton.gameObject.SetActive(!owned);
        buyButton.interactable = !owned && balance >= price;
        equipButton.gameObject.SetActive(owned);
        equipButtonLabel.text = equipped ? "Desequipar" : "Equipar";
    }

    private void Buy()
    {
        bool purchased = CoinWallet.TryBuy(skin);
        shopMenu.Refresh();

        if (purchased && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(equipButton.gameObject);
    }

    private void ToggleEquip()
    {
        ShipSkin nextSkin = CoinWallet.EquippedSkin == skin ? ShipSkin.Default : skin;
        CoinWallet.SetEquippedSkin(nextSkin);
        shopMenu.Refresh();
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class ShopMenu : MonoBehaviour
{
    //DEBUG: Resetear todas las compras de naves
    #if UNITY_EDITOR
        [ContextMenu("Reset Ship Purchases (Testing)")]
        private void ResetShipPurchasesForTesting()
        {
            CoinWallet.ResetShipPurchasesForTesting();
        }
    #endif

    //DEBUG: Desbloquear todas las naves
    #if UNITY_EDITOR
        [ContextMenu("Unlock All Ships (Testing)")]
        private void UnlockAllShipsForTesting()
        {
            CoinWallet.UnlockAllShipsForTesting();
        }
    #endif

    //DEBUG: Resetear el balance a 0 monedas
    #if UNITY_EDITOR
        [ContextMenu("Reset Coin Balance (Testing)")]
        private void ResetBalanceForTesting()
        {
            CoinWallet.ResetBalanceForTesting();
        }
    #endif

    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private Button shopButton;
    [SerializeField] private Button backButton;
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private ShopItemView[] items;

    private void Awake()
    {
        foreach (ShopItemView item in items)
            item.Initialize(this);
    }

    public void OpenShop()
    {
        GameAudio.PlayMenuClick();
        mainMenuPanel.SetActive(false);
        shopPanel.SetActive(true);
        Refresh();
        SelectButton(backButton);
    }

    public void CloseShop()
    {
        GameAudio.PlayMenuClick();
        shopPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
        SelectButton(shopButton);
    }

    public void Refresh()
    {
        int balance = CoinWallet.Balance;
        ShipSkin equippedSkin = CoinWallet.EquippedSkin;
        balanceText.text = balance.ToString();

        foreach (ShopItemView item in items)
            item.Refresh(balance, equippedSkin);
    }

    private static void SelectButton(Button button)
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(button.gameObject);
    }
}

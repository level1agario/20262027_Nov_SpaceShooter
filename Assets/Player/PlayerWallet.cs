using TMPro;
using UnityEngine;

public sealed class PlayerWallet : MonoBehaviour
{
    [SerializeField] private TMP_Text coinAmountText;

    private void Awake()
    {
        UpdateDisplay();
    }

    public void AddCoins(int amount)
    {
        CoinWallet.AddCoins(amount);
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        coinAmountText.text = CoinWallet.Balance.ToString();
    }
}
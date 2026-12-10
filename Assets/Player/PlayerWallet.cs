using TMPro;
using UnityEngine;

public sealed class PlayerWallet : MonoBehaviour
{
    private const string BalanceKey = "CoinBalance";

    [SerializeField] private TMP_Text coinAmountText;

    private int balance;

    private void Awake()
    {
        balance = PlayerPrefs.GetInt(BalanceKey, 0);
        UpdateDisplay();
    }

    public void AddCoins(int amount)
    {
        balance += amount;
        PlayerPrefs.SetInt(BalanceKey, balance);
        PlayerPrefs.Save();
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        coinAmountText.text = balance.ToString();
    }
}
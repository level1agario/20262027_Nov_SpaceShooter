using UnityEngine;

public static class CoinWallet
{
    //DEBUG: Resetear todas las compras de naves
    #if UNITY_EDITOR
    public static void ResetShipPurchasesForTesting()
        {
            PlayerPrefs.DeleteKey(GetOwnershipKey(ShipSkin.Silver));
            PlayerPrefs.DeleteKey(GetOwnershipKey(ShipSkin.Gold));
            PlayerPrefs.DeleteKey(GetOwnershipKey(ShipSkin.Diamond));
            PlayerPrefs.DeleteKey(EquippedSkinKey);
            PlayerPrefs.DeleteKey("GoldShipEquipped");
            PlayerPrefs.Save();
        }
    #endif

    //DEBUG: Desbloquear todas las naves
    #if UNITY_EDITOR
        public static void UnlockAllShipsForTesting()
        {
            ShipSkin equippedSkin = EquippedSkin;

            PlayerPrefs.SetInt(GetOwnershipKey(ShipSkin.Silver), 1);
            PlayerPrefs.SetInt(GetOwnershipKey(ShipSkin.Gold), 1);
            PlayerPrefs.SetInt(GetOwnershipKey(ShipSkin.Diamond), 1);

            SetEquippedSkin(equippedSkin);
        }
    #endif

    //DEBUG: Resetear el balance a 0 monedas
    #if UNITY_EDITOR
        public static void ResetBalanceForTesting()
        {
            PlayerPrefs.SetInt(BalanceKey, 0);
            PlayerPrefs.Save();
        }
    #endif

    private const string BalanceKey = "CoinBalance";
    private const string EquippedSkinKey = "EquippedShipSkin";

    public static int Balance => PlayerPrefs.GetInt(BalanceKey, 0);

    public static ShipSkin EquippedSkin
    {
        get
        {
            // Preserve the choice made before the shop supported multiple skins.
            int legacySkin = Owns(ShipSkin.Gold) &&
                PlayerPrefs.GetInt("GoldShipEquipped", 1) == 1
                ? (int)ShipSkin.Gold
                : (int)ShipSkin.Default;
            var skin = (ShipSkin)PlayerPrefs.GetInt(EquippedSkinKey, legacySkin);
            return Owns(skin) ? skin : ShipSkin.Default;
        }
    }

    public static int GetPrice(ShipSkin skin) => skin switch
    {
        ShipSkin.Silver => 100,
        ShipSkin.Gold => 1000,
        ShipSkin.Diamond => 10000,
        _ => 0
    };

    public static bool Owns(ShipSkin skin)
    {
        string key = GetOwnershipKey(skin);
        return skin == ShipSkin.Default ||
            (key != null && PlayerPrefs.GetInt(key, 0) == 1);
    }

    public static void AddCoins(int amount)
    {
        PlayerPrefs.SetInt(BalanceKey, Balance + amount);
        PlayerPrefs.Save();
    }

    public static bool TryBuy(ShipSkin skin)
    {
        string key = GetOwnershipKey(skin);
        int balance = Balance;
        int price = GetPrice(skin);

        if (key == null || Owns(skin) || balance < price)
            return false;

        PlayerPrefs.SetInt(BalanceKey, balance - price);
        PlayerPrefs.SetInt(key, 1);
        SetEquippedSkin(skin);
        return true;
    }

    public static void SetEquippedSkin(ShipSkin skin)
    {
        if (!Owns(skin))
            return;

        PlayerPrefs.SetInt(EquippedSkinKey, (int)skin);
        PlayerPrefs.Save();
    }

    private static string GetOwnershipKey(ShipSkin skin) => skin switch
    {
        ShipSkin.Silver => "SilverShipOwned",
        ShipSkin.Gold => "GoldShipOwned",
        ShipSkin.Diamond => "DiamondShipOwned",
        _ => null
    };
}

using System.Collections.Generic;
using UnityEngine;

public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // player data with caching
    private PlayerData _data = new PlayerData();

    // Save and Load for Currency
    public Currency Load(CurrencyType type)
    {
        Currency currency = new Currency(type, _data.Currencies.GetValueOrDefault(type));
        return currency;
    }

    public void Save(Currency currency)
    {
        Debug.Log("Saving");
        _data.Currencies[currency.Type] = currency.Amount;
    }

    // Save and Load for Upgrade Level 
    public int LoadLevel(UpgradeType type)
    {
        return _data.Upgrades[type];
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        Debug.Log("Saving");
        _data.Upgrades[type] = level;
    }
}
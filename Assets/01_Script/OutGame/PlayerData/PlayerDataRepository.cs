using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // player data with caching
    private PlayerData _data = new PlayerData();

    // Save and Load at Server
    public async UniTask LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync("/player");

        if (response.IsSuccess)
        {
            // JsonUtility는 Dictionary를 다루지 못해 Newtonsoft로 읽는다. 내용이 없으면 빈 데이터로 시작한다.
            _data = JsonConvert.DeserializeObject<PlayerData>(response.Body) ?? new PlayerData();
        }
        else
        {
            // if failed
            throw new Exception("Failed to load player data from server");
        }
    }

    public async UniTask SaveAsync()
    {
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json);
        if (response.IsSuccess)
        {
            Debug.Log("Success Saving at Server!");
        }
        else
        {
            Debug.Log("Failed Saving at Server!");
        }
    }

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

        SaveAsync().Forget();
    }

    // Save and Load for Upgrade Level 
    public int LoadLevel(UpgradeType type)
    {
        return _data.Upgrades.GetValueOrDefault(type);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        Debug.Log("Saving");
        _data.Upgrades[type] = level;

        SaveAsync().Forget();
    }
}
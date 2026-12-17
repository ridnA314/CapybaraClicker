using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Unity.VisualScripting;
using UnityEngine;

public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // player data with caching
    private PlayerData _data = new PlayerData();
    private readonly string _accessToken;

    private CancellationTokenSource _saveToken;
    private const float SaveIntervalSeconds = 4f;
    private bool _isSaving;

    public ServerPlayerDataRepository(string accessToken)
    {
        _accessToken = accessToken;
    }

    // Save and Load at Server
    public async UniTask LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync("/player", _accessToken);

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
        ServerResponse response = await ServerApi.PostAsync("/player", json, _accessToken);
        if (response.IsSuccess)
        {
            Debug.Log("Success Saving at Server!");
        }
        else
        {
            Debug.Log("Failed Saving at Server!");
        }

        _isSaving = false;
    }

    // Save and Load for Currency
    public Currency Load(CurrencyType type)
    {
        Currency currency = new Currency(type, _data.Currencies.GetValueOrDefault(type));
        return currency;
    }

    public void Save(Currency currency)
    {
        if (_isSaving) return;

        _data.Currencies[currency.Type] = currency.Amount;

        //업데이트된 재화가 Gem같은 HardCurrency라면 예약하지 않고 바로 서버에 저장
        if (currency.Type == CurrencyType.Gem)
        {
            SaveAsync().Forget();
            return;
        }

        if (!_saveToken.IsUnityNull())
        {
            /*원래 기존 작업 취소했으나 골드가 계속 변해서 방식 변셩
            _saveToken.Cancel();
            _saveToken.Dispose();
            */
            return;
        }

        _saveToken = new CancellationTokenSource();
        ReserveSaveAsync(_saveToken.Token).Forget();
    }

    // Save and Load for Upgrade Level 
    public int LoadLevel(UpgradeType type)
    {
        return _data.Upgrades.GetValueOrDefault(type);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        if (_isSaving) return;

        _data.Upgrades[type] = level;

        if (!_saveToken.IsUnityNull())
        {
            _saveToken.Cancel();
            _saveToken.Dispose();
        }

        _saveToken = new CancellationTokenSource();
        ReserveSaveAsync(_saveToken.Token).Forget();
    }

    private async UniTask ReserveSaveAsync(CancellationToken token = default)
    {
        while (!token.IsCancellationRequested)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(SaveIntervalSeconds), ignoreTimeScale: true,
                cancellationToken: token);

            _isSaving = true;
            await SaveAsync();
        }
    }
}
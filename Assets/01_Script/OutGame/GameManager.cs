using System;
using UnityEngine;

public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    private double _gold;
    private double _gem;

    public double Gold => _gold;
    public double Gem => _gem;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    public event Action OnCurrencyChanged;

    public void EarnGold(double gold)
    {
        if (gold <= 0) return;
        _gold += gold;

        OnCurrencyChanged?.Invoke();
        Debug.Log($"Gold Earned: {gold}, Current Gold : {_gold}");
    }

    public void EarnGem(double gem)
    {
        if (gem <= 0) return;
        _gem += gem;

        OnCurrencyChanged?.Invoke();
    }

    // 골드를 쓰고, 모자라서 쓰지 못하면 false를 돌려준다
    public bool TrySpendGold(double gold)
    {
        // 0 이하이거나 가진 골드보다 많으면 쓰지 않는다
        if (gold <= 0 || _gold < gold) return false;

        // 골드를 빼고 성공을 알린다
        _gold -= gold;
        OnCurrencyChanged?.Invoke();
        return true;
    }

    // 젬을 쓰고, 모자라서 쓰지 못하면 false를 돌려준다
    public bool TrySpendGem(double gem)
    {
        // 0 이하이거나 가진 젬보다 많으면 쓰지 않는다
        if (gem <= 0 || _gem < gem) return false;

        // 젬을 빼고 성공을 알린다
        _gem -= gem;
        OnCurrencyChanged?.Invoke();
        return true;
    }
}

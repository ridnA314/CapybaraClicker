using System.Collections.Generic;

// Player Data Class that send and get with server
public class PlayerData
{
    public Dictionary<CurrencyType, double> Currencies = new();
    public Dictionary<UpgradeType, int> Upgrades = new();
}
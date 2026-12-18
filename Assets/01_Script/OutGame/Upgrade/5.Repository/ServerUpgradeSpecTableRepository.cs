using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class ServerUpgradeSpecTableRepository : IUpgradeSpecTableRepository
{
    private readonly string _url;

    public ServerUpgradeSpecTableRepository(string url)
    {
        _url = url;
    }

    // Get Server Table and change to UpgradeSpec List
    // If process failed, return null
    public async Task<IReadOnlyList<UpgradeSpec>> LoadSpecsAsync()
    {
        try
        {
            ServerResponse response = await ServerApi.GetAsync(_url, AccountManager.Instance.AccessToken);
            if (!response.IsSuccess)
            {
                Debug.LogWarning($"Cannot take Upgrade Table : {response.StatusCode}, {response.Body}");
                return null;
            }

            // JSON -> DTO
            Debug.Log($"Successfully Loaded Upgrade Table : {response.StatusCode}, {response.Body}");
            UpgradeSpecTableDTO table = JsonUtility.FromJson<UpgradeSpecTableDTO>(response.Body);
            if (table == null || table.specs == null)
            {
                Debug.LogWarning("no exist upgrade spec in response.");
                return null;
            }

            // Casting to enum by row
            List<UpgradeSpec> specs = new List<UpgradeSpec>(table.specs.Count);
            foreach (UpgradeSpecDTO spec in table.specs)
            {
                if (spec == null)
                {
                    Debug.LogWarning("exist empty upgrade spec in table");
                    return null;
                }

                // check upgrade type boundary
                if (!Enum.TryParse(spec.type, true, out UpgradeType type) || !Enum.IsDefined(typeof(UpgradeType), type))
                {
                    Debug.LogWarning($"upgrade type not matched: {spec.type}");
                    return null;
                }

                // check currency type boundary
                if (!Enum.TryParse(spec.cost_currency_type, true, out CurrencyType costCurrencyType)
                    || !Enum.IsDefined(typeof(CurrencyType), costCurrencyType))
                {
                    Debug.LogWarning($"incorrect cost type : {spec.type} {spec.cost_currency_type}");
                    return null;
                }

                // create upgrade spec by taken values
                specs.Add(new UpgradeSpec(type, spec.display_name, spec.description_format, costCurrencyType,
                    spec.base_cost, spec.cost_growth_rate, spec.effect_per_level, spec.max_level));
            }

            return specs;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"failed : {e.Message}");
            return null;
        }
    }
}

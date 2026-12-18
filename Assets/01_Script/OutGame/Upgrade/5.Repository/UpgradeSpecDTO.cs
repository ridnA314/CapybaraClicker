using System;

// 서버가 보내는 업그레이드 기획 값 한 줄의 JSON 모양. 필드 이름은 JSON 키와 같아야 한다.
[Serializable]
public class UpgradeSpecDTO
{
    public string type;
    public string display_name;
    public string description_format;
    public string cost_currency_type;
    public double base_cost;
    public double cost_growth_rate;
    public double effect_per_level;
    public int max_level;
}

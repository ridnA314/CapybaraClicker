using System;
using UnityEngine;

// 출석 칸 하나의 보상 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceRewardSpec
{
    [SerializeField] private CurrencyType _currencyType = CurrencyType.Gem;
    [SerializeField] private double _amount = 1;

    // Unity 직렬화와 Inspector가 쓰는 기본 생성자.
    public AttendanceRewardSpec()
    {
        throw new NotImplementedException();
    }

    // 테스트에서 값을 정해 만들 때 쓰는 생성자. 검사는 하지 않는다.
    public AttendanceRewardSpec(CurrencyType currencyType, double amount)
    {
        throw new NotImplementedException();
    }

    public CurrencyType CurrencyType => throw new NotImplementedException();

    public double Amount => throw new NotImplementedException();
}

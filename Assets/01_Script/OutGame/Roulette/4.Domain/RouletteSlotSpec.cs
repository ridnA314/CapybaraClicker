using System;
using UnityEngine;

// 룰렛 칸 하나의 기획 값(젬 수량, 가중치). Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class RouletteSlotSpec
{
    [SerializeField] private double _amount = 1;
    [SerializeField] private int _weight = 1;

    // Unity 직렬화와 Inspector가 쓰는 기본 생성자.
    public RouletteSlotSpec()
    {
        // 칸은 필드에 적힌 기본값(젬 1, 가중치 1)으로 둔다.
    }

    // 테스트에서 값을 정해 만들 때 쓰는 생성자. 검사는 하지 않는다.
    public RouletteSlotSpec(double amount, int weight)
    {
        // 받은 값을 그대로 칸에 넣는다.
        _amount = amount;
        _weight = weight;
    }

    // 이 칸의 젬 수량.
    public double Amount => _amount;

    // 이 칸이 뽑힐 가중치.
    public int Weight => _weight;
}

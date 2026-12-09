using System.Collections.Generic;
using UnityEngine;

// 룰렛 칸 6개와 하루 최대 횟수, 회전 시간, 최소 바퀴 수를 들고 있는 룰렛 기획 값 표 ScriptableObject.
[CreateAssetMenu(fileName = "RouletteTable", menuName = "CapybaraClicker/Roulette Table")]
public class RouletteTableSO : ScriptableObject
{
    [SerializeField] private List<RouletteSlotSpec> _slots = new List<RouletteSlotSpec>();
    [SerializeField] private int _dailyMaxCount = 3;
    [SerializeField] private float _spinDuration = 4f;
    [SerializeField] private int _minTurns = 5;

    // 칸 번호 순서대로의 칸 기획 값.
    public IReadOnlyList<RouletteSlotSpec> Slots => _slots;

    // 하루에 돌릴 수 있는 최대 횟수.
    public int DailyMaxCount => _dailyMaxCount;

    // 휠이 돌기 시작해서 멈출 때까지의 시간(초).
    public float SpinDuration => _spinDuration;

    // 목표 칸까지 가기 전에 도는 최소 바퀴 수.
    public int MinTurns => _minTurns;
}

using UnityEngine;

// 피버 기획 값 표 ScriptableObject. 읽기 프로퍼티만 내어 준다.
[CreateAssetMenu(fileName = "FeverTable", menuName = "CapybaraClicker/Fever Table")]
public class FeverTableSO : ScriptableObject
{
    [SerializeField] private int _clicksToFever = 30;
    [SerializeField] private float _duration = 8f;
    [SerializeField] private double _damageMultiplier = 2;

    // 피버까지 필요한 수동 클릭 수
    public int ClicksToFever => _clicksToFever;

    // 피버 지속 시간(초)
    public float Duration => _duration;

    // 피버 중 대미지 배율
    public double DamageMultiplier => _damageMultiplier;
}

using System;
using System.Collections;
using UnityEngine;

// 룰렛 휠을 시계 방향으로 돌려 목표 칸의 가운데가 Pin 아래에 오도록 감속해 멈추는 UI 클래스.
public class UI_RouletteWheel : MonoBehaviour
{
    // 한 바퀴 각도.
    private const float FullTurn = 360f;

    // 칸 0의 가운데 각도(휠 위쪽 Pin 기준, 반시계 방향). 프리팹에서 칸 0이 위에서 왼쪽으로 30° 자리에 있다.
    [SerializeField] private float _firstSlotAngle = 30f;

    // 지금까지 시계 방향으로 돈 각도. 다음 회전은 이 각도에서 이어서 시작한다.
    private float _currentAngle;

    // 목표 칸까지 돌 각도를 구한다. 시계 방향으로 minTurns바퀴 + 현재 각도에서 목표 칸 가운데까지의 거리만큼 돈다.
    public static float CalculateTargetAngle(float currentAngle, int slot, int slotCount, int minTurns, float firstSlotAngle)
    {
        // 목표 칸 가운데의 각도를 구한다.
        float slotCenter = firstSlotAngle + slot * FullTurn / slotCount;

        // 현재 각도에서 목표 칸 가운데까지 시계 방향으로 더 가야 하는 각도(0 이상 360 미만)를 구한다.
        float remainder = Mathf.Repeat(slotCenter - currentAngle, FullTurn);

        // 최소 바퀴 수를 더해 목표 각도를 돌려준다.
        return currentAngle + minTurns * FullTurn + remainder;
    }

    // 목표 칸까지 duration초 동안 감속하며 돌고, 멈추면 onFinished를 부른다.
    public void Spin(int slot, float duration, int minTurns, Action onFinished)
    {
        // 지난번에 멈춘 각도를 한 바퀴 안으로 줄여 숫자가 계속 커지지 않게 한다.
        _currentAngle = Mathf.Repeat(_currentAngle, FullTurn);

        // 목표 각도를 구해 회전을 시작한다.
        float targetAngle = CalculateTargetAngle(_currentAngle, slot, RouletteTable.SlotCount, minTurns, _firstSlotAngle);
        StartCoroutine(SpinRoutine(_currentAngle, targetAngle, duration, onFinished));
    }

    private IEnumerator SpinRoutine(float startAngle, float targetAngle, float duration, Action onFinished)
    {
        // 게임 시간으로 진행해 일시정지·백그라운드 동안에는 멈춰 있게 한다.
        float elapsed = 0f;
        while (elapsed < duration)
        {
            // 지난 비율로 ease-out(1 − (1 − t)³) 각도를 구해 휠을 돌린다.
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            ApplyAngle(Mathf.Lerp(startAngle, targetAngle, eased));
            yield return null;
        }

        // 목표 각도에 정확히 맞추고 끝났다고 알린다.
        ApplyAngle(targetAngle);
        onFinished?.Invoke();
    }

    private void ApplyAngle(float angle)
    {
        // 시계 방향 각도를 기억하고, Unity의 z 회전(반시계가 +)으로 바꿔 넣는다.
        _currentAngle = angle;
        transform.localEulerAngles = new Vector3(0f, 0f, -angle);
    }
}

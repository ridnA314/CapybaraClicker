using DG.Tweening;
using UnityEngine;

// 카피바라를 직접 눌렀을 때 메인 카메라를 잠깐 흔드는 피드백
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("흔들기 (DOShakePosition)")]
    [SerializeField] private float _duration = 0.15f;
    [SerializeField] private float _strength = 0.15f;
    [SerializeField] private int _vibrato = 20;
    [SerializeField] private float _randomness = 90f;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 메인 카메라를 찾고 없으면 알린다
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError($"{name}의 CameraShakeFeedback: MainCamera 태그가 붙은 카메라를 찾지 못했습니다.", this);
            return;
        }

        // 흔들 대상과 원래 위치를 저장해 둔다
        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.localPosition;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 직접 누른 클릭이 아니면 흔들지 않는다
        if (clickInfo.ClickType != ClickType.Manul) return;

        // 카메라가 없으면 흔들 수 없다
        if (_cameraTransform == null) return;

        // 이전 흔들기를 끊고 원래 위치에서 다시 시작한다
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;

        // 카메라를 흔든 뒤 원래 위치로 돌아오게 한다
        _cameraTransform.DOShakePosition(_duration, _strength, _vibrato, _randomness)
            .OnComplete(() => _cameraTransform.localPosition = _originalPosition);
    }
}

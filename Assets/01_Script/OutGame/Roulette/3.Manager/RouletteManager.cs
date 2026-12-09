using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 룰렛 기획 값 표와 룰렛 엔티티를 들고, 오늘 날짜로 추첨과 횟수 기록·저장을 맡는 싱글톤 클래스.
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    // 로그인하지 않았을 때 여는 씬 이름.
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private RouletteTableSO _table;

    // 검사를 통과한 룰렛 표.
    private RouletteTable _rouletteTable;

    // 지금 룰렛 상태. 상태를 바꾸는 곳은 이 Manager뿐이다.
    private Roulette _roulette;

    // 쓴 횟수와 마지막 날짜를 저장하고 불러오는 저장소. 만든 뒤에는 약속 타입으로만 든다.
    private IRouletteRepository _repository;

    // 마지막으로 계산해 둔 남은 횟수. 앱 복귀 때 다시 계산한 값과 비교한다.
    private int _remaining;

    // 쓴 횟수나 날짜가 바뀔 때마다 바뀐 뒤의 룰렛을 담아 한 번 호출되는 상태 이벤트.
    public event Action<IReadOnlyRoulette> OnRouletteChanged;

    // 돌렸을 때만 뽑힌 칸과 보상을 담아 한 번 호출되는 사건 이벤트.
    public event Action<RouletteSpinResult> OnSpun;

    // 오늘 날짜. DateTime.Now.Date를 읽는 유일한 곳이다.
    public DateTime Today => DateTime.Now.Date;

    // 지금 룰렛 상태를 읽기 전용으로 내어 준다. 하루 최대 횟수는 Current.DailyMax로 읽는다.
    public IReadOnlyRoulette Current => _roulette;

    // 휠이 돌기 시작해서 멈출 때까지의 시간(초).
    public float SpinDuration => _rouletteTable.SpinDuration;

    // 목표 칸까지 가기 전에 도는 최소 바퀴 수.
    public int MinTurns => _rouletteTable.MinTurns;

    // 표를 검사해 룰렛 표를 만들고, 로그인한 이메일로 저장소를 만들어 저장된 상태로 룰렛을 복원한다.
    // 로그인하지 않았으면 경고를 남기고 LoginScene을 열며, 씬이 바뀌기 전 한 프레임 동안 읽을 수 있게 저장소 없이 한 번도 돌리지 않은 룰렛을 만든다.
    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다.
        base.Awake();

        // 표가 연결되지 않았으면 시작할 수 없다.
        if (_table == null)
        {
            throw new InvalidOperationException("RouletteTableSO가 연결되지 않았습니다.");
        }

        // 표를 검사해 룰렛 표를 만든다. 잘못된 값이면 생성자가 무엇이 잘못됐는지 모두 적어 예외를 던진다.
        _rouletteTable = new RouletteTable(_table.Slots, _table.DailyMaxCount, _table.SpinDuration, _table.MinTurns);

        // 로그인한 계정의 이메일을 읽는다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;

        // 로그인하지 않고 바로 플레이했으면 경고를 남기고 로그인 씬을 연다.
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning($"로그인한 이메일이 없어 {LoginSceneName}을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);

            // 씬이 바뀌기 전 한 프레임 동안 화면이 읽을 수 있게 저장소 없이 한 번도 돌리지 않은 룰렛을 만든다.
            _roulette = new Roulette(_rouletteTable.DailyMaxCount);
            _remaining = _roulette.GetRemaining(Today);
            return;
        }

        // 그 이메일로 저장소를 만든다.
        _repository = new PlayerPrefsRouletteRepository(email);

        // 저장된 쓴 횟수와 마지막 날짜로 룰렛을 복원한다. 깨졌으면 "오늘, 다 씀"으로 고친다.
        int usedCount = _repository.LoadUsedCount(out bool usedCountBroken);
        _roulette = Roulette.Restore(usedCount, usedCountBroken, _repository.LoadLastSpinDate(), Today, _rouletteTable.DailyMaxCount, out bool repaired);

        // 고친 값은 날짜와 쓴 횟수 모두 바로 저장한다.
        if (repaired)
        {
            Save(true);
        }

        // 앱 복귀 때 비교할 남은 횟수를 계산해 둔다.
        _remaining = _roulette.GetRemaining(Today);
    }

    // 앱이 백그라운드에서 돌아오면 남은 횟수를 다시 계산하고, 이전과 달라졌을 때만 OnRouletteChanged를 한 번 낸다.
    private void OnApplicationPause(bool pause)
    {
        // 백그라운드로 갈 때나 아직 복원 전이면 아무것도 하지 않는다.
        if (pause || _roulette == null)
        {
            return;
        }

        // 오늘 날짜로 남은 횟수를 다시 계산한다.
        int remaining = _roulette.GetRemaining(Today);

        // 이전과 같으면 알리지 않는다.
        if (remaining == _remaining)
        {
            return;
        }

        // 새 값을 기억하고 구독자에게 한 번 알린다.
        _remaining = remaining;
        OnRouletteChanged?.Invoke(_roulette);
    }

    // 오늘 날짜 기준 남은 횟수.
    public int GetRemaining()
    {
        // 오늘 날짜로 엔티티에 묻는다.
        return _roulette.GetRemaining(Today);
    }

    // 오늘 돌릴 수 있는지 본다.
    public bool CanSpin()
    {
        // 오늘 날짜로 엔티티에 묻는다.
        return _roulette.CanSpin(Today);
    }

    // 칸 번호(0부터)의 보상을 돌려준다.
    public Currency GetReward(int slot)
    {
        // 룰렛 표에서 그 칸의 보상을 읽는다.
        return _rouletteTable.GetReward(slot);
    }

    // 가중치로 칸을 뽑고 오늘 날짜로 한 번 돌린 것을 기록해 저장한다. 성공하면 OnRouletteChanged → OnSpun 순서로 한 번씩 낸다.
    public bool TrySpin(out RouletteSpinResult result)
    {
        // 한 번의 돌리기 안에서는 같은 날짜를 쓰도록 오늘 날짜를 한 번만 읽는다.
        DateTime today = Today;

        // 날짜가 바뀌는지 알 수 있게 돌리기 전 날짜를 기억한다.
        LastSpinDate dateBefore = _roulette.LastSpinDate;

        // 오늘 날짜로 돌린 것을 기록한다. 엔티티가 거절하면 결과 없이 실패한다.
        if (!_roulette.TrySpin(today))
        {
            result = default;
            return false;
        }

        // 난수를 만들어 가중치로 칸을 뽑는다. 난수를 만드는 곳은 여기뿐이다.
        int roll = UnityEngine.Random.Range(0, _rouletteTable.TotalWeight);
        int slot = _rouletteTable.PickSlot(roll);

        // 날짜 → 쓴 횟수 순서로 저장한다. 같은 날 두 번째부터는 날짜가 그대로라 쓴 횟수만 저장한다.
        Save(_roulette.LastSpinDate != dateBefore);

        // 돌린 뒤의 남은 횟수를 기억해 복귀 때 헛 이벤트가 나지 않게 한다.
        _remaining = _roulette.GetRemaining(today);

        // 뽑힌 칸과 보상으로 결과를 만든다.
        result = new RouletteSpinResult(slot, _rouletteTable.GetReward(slot));

        // 상태가 바뀐 것을 먼저 알리고, 돌린 사건을 알린다.
        OnRouletteChanged?.Invoke(_roulette);
        OnSpun?.Invoke(result);
        return true;
    }

    // 마지막 날짜를 먼저, 쓴 횟수를 나중에 저장한다. 사이에 꺼져도 하루 횟수가 다시 채워지지 않는 순서다. 날짜는 바뀌었을 때만 저장한다.
    private void Save(bool dateChanged)
    {
        // 날짜가 바뀌었으면 먼저 저장한다.
        if (dateChanged)
        {
            _repository.SaveLastSpinDate(_roulette.LastSpinDate.Date);
        }

        // 쓴 횟수를 나중에 저장한다.
        _repository.SaveUsedCount(_roulette.UsedCount);
    }
}

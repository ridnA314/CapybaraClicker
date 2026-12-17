using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 보상 표(서버 우선, 실패하면 로컬 SO)와 출석 엔티티를 들고, 오늘 날짜로 수령을 기록하고 저장하는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 로그인하지 않았을 때 여는 씬 이름.
    private const string LoginSceneName = "LoginScene";

    // 서버에서 받지 못했을 때 쓰는 로컬 보상 표.
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 서버에서 보상 표를 받는 주소.
    [SerializeField] private string _rewardTableUrl = "http://localhost:8000/tables/attendance_reward";

    // 서버 응답을 기다리는 최대 초.
    [SerializeField] private int _rewardTableTimeoutSeconds = 5;

    // 검사를 통과한 보상 표. 로컬 표로 시작하고, 서버 표를 받으면 그것으로 바꾼다.
    private AttendanceRewardTable _rewards;

    // 서버에서 보상 표를 받아 오는 저장소. 만든 뒤에는 약속 타입으로만 든다.
    private IAttendanceRewardTableRepository _rewardTableRepository;

    // 지금 출석 상태. 상태를 바꾸는 곳은 이 Manager뿐이다.
    private Attendance _attendance;

    // 마지막으로 계산해 둔 "오늘 받을 수 있는지". 앱 복귀 때 다시 계산한 값과 비교한다.
    private bool _canClaim;

    // 받은 총 일수와 마지막 수령 날짜를 저장하고 불러오는 저장소. 만든 뒤에는 약속 타입으로만 든다.
    private IAttendanceRepository _repository;

    // 수령이 기록될 때마다 바뀐 뒤의 출석을 담아 한 번 호출되는 이벤트.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 오늘 날짜. DateTime.Now.Date를 읽는 유일한 곳이다.
    public DateTime Today => DateTime.Now.Date;

    // 지금 출석 상태를 읽기 전용으로 내어 준다.
    public IReadOnlyAttendance Current => _attendance;

    // 로컬 표를 검사해 보상 표를 먼저 만들고, 로그인한 이메일로 저장소를 만들어 저장된 상태로 출석을 복원한 뒤, 서버 표를 받아 오면 그것으로 바꾼다.
    // 로그인하지 않았으면 경고를 남기고 LoginScene을 열며, 씬이 바뀌기 전 한 프레임 동안 읽을 수 있게 저장소 없이 한 번도 받지 않은 출석을 만든다.
    protected override async void Awake()
    {
        // 싱글톤 등록을 먼저 마친다.
        base.Awake();

        // 표가 연결되지 않았으면 시작할 수 없다.
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        // 로컬 표를 검사해 보상 표를 먼저 만든다. 서버 응답을 기다리는 동안과 서버 실패 때 이 표를 쓴다. 잘못된 표면 생성자가 무엇이 잘못됐는지 적어 예외를 던진다.
        _rewards = new AttendanceRewardTable(_rewardTable.Rewards);

        // 로그인한 계정의 이메일을 읽는다.
        bool checkAccount = AccountManager.Instance != null && AccountManager.Instance.IsLoggedIn;

        // 로그인하지 않고 바로 플레이했으면 경고를 남기고 로그인 씬을 연다.
        if (!checkAccount)
        {
            Debug.LogWarning($"로그인한 이메일이 없어 {LoginSceneName}을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);

            // 씬이 바뀌기 전 한 프레임 동안 화면이 읽을 수 있게 저장소 없이 한 번도 받지 않은 출석을 만든다.
            _attendance = new Attendance();
            _canClaim = _attendance.CanClaim(Today);
            return;
        }

        // 그 이메일로 저장소를 만든다.
        _repository = new PlayerPrefsAttendanceRepository(AccountManager.Instance.Email);

        // 저장된 받은 총 일수와 마지막 수령 날짜로 출석을 복원한다. 날짜가 깨졌으면 오늘로 고친다.
        _attendance = Attendance.Restore(_repository.LoadClaimedCount(), _repository.LoadLastClaimDate(), Today, out bool repaired);

        // 고친 날짜는 바로 저장한다.
        if (repaired)
        {
            _repository.SaveLastClaimDate(_attendance.LastClaimDate.Date);
        }

        // 앱 복귀 때 비교할 지난번 판정을 계산해 둔다.
        _canClaim = _attendance.CanClaim(Today);

        // 서버 보상 표 저장소를 만들고, 서버 표를 받아 오면 로컬 표 대신 쓴다.
        _rewardTableRepository = new ServerAttendanceRewardTableRepository(_rewardTableUrl, _rewardTableTimeoutSeconds);
        await LoadServerRewardsAsync();
    }

    // 서버에서 보상 표를 받아 검사를 통과하면 보상 표를 바꾸고 OnAttendanceChanged를 한 번 낸다. 받지 못했거나 잘못됐으면 로컬 표를 그대로 둔다.
    private async Task LoadServerRewardsAsync()
    {
        // 서버에서 보상 목록을 받는다. 받지 못했으면 null이다.
        IReadOnlyList<AttendanceRewardSpec> serverRewards = await _rewardTableRepository.LoadRewardsAsync();

        // 기다리는 동안 이 오브젝트가 파괴됐으면 아무것도 하지 않는다.
        if (this == null)
        {
            return;
        }

        // 받지 못했으면 로컬 표를 그대로 쓴다.
        if (serverRewards == null)
        {
            Debug.LogWarning("서버 출석 보상 표를 받지 못해 로컬 표를 사용합니다.");
            return;
        }

        // 서버 표가 잘못됐으면 무엇이 잘못됐는지 남기고 로컬 표를 그대로 쓴다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(serverRewards);
        if (errors.Count > 0)
        {
            Debug.LogWarning($"서버 출석 보상 표가 잘못되어 로컬 표를 사용합니다.\n{string.Join("\n", errors)}");
            return;
        }

        // 서버 표로 바꾸고, 다시 그리도록 구독자에게 한 번 알린다.
        _rewards = new AttendanceRewardTable(serverRewards);
        if (_attendance != null)
        {
            OnAttendanceChanged?.Invoke(_attendance);
        }
    }

    // 앱이 백그라운드에서 돌아오면 오늘 받을 수 있는지 다시 계산하고, 이전과 달라졌을 때만 OnAttendanceChanged를 한 번 낸다.
    private void OnApplicationPause(bool pause)
    {
        // 백그라운드로 갈 때나 아직 복원 전이면 아무것도 하지 않는다.
        if (pause || _attendance == null)
        {
            return;
        }

        // 오늘 날짜로 받을 수 있는지 다시 계산한다.
        bool canClaim = _attendance.CanClaim(Today);

        // 이전 판정과 같으면 알리지 않는다.
        if (canClaim == _canClaim)
        {
            return;
        }

        // 새 판정을 기억하고 구독자에게 한 번 알린다.
        _canClaim = canClaim;
        OnAttendanceChanged?.Invoke(_attendance);
    }

    // 칸 번호(0부터)의 보상을 돌려준다.
    public Currency GetReward(int slot)
    {
        // 보상 표에서 그 칸의 보상을 읽어 돌려준다.
        return _rewards.GetReward(slot);
    }

    // 오늘 받을 수 있는지 본다.
    public bool CanClaim()
    {
        // 오늘 날짜로 엔티티에 묻는다.
        return _attendance.CanClaim(Today);
    }

    // 오늘 기준 칸(0부터)의 표시 상태를 돌려준다.
    public AttendanceSlotState GetSlotState(int slot)
    {
        // 오늘 날짜로 엔티티에 묻는다. 범위 밖 칸 번호의 예외는 그대로 올린다.
        return _attendance.GetSlotState(slot, Today);
    }

    // 오늘 날짜로 수령을 기록하고 받은 칸의 보상을 reward에 담는다. 성공하면 마지막 수령 날짜를 먼저, 받은 총 일수를 나중에 저장한 뒤 OnAttendanceChanged를 한 번 낸다.
    public bool TryClaim(out Currency reward)
    {
        // 오늘 받을 수 없으면 보상 없이 실패한다.
        if (!_attendance.TryClaim(Today, out int slot))
        {
            reward = default;
            return false;
        }

        // 받은 칸의 보상을 담는다.
        reward = _rewards.GetReward(slot);

        // 마지막 수령 날짜를 먼저 저장한다.
        _repository.SaveLastClaimDate(_attendance.LastClaimDate.Date);

        // 받은 총 일수를 나중에 저장한다.
        _repository.SaveClaimedCount(_attendance.ClaimedCount);

        // 받은 뒤의 판정을 기억해 복귀 때 헛 이벤트가 나지 않게 한다.
        _canClaim = _attendance.CanClaim(Today);

        // 바뀐 뒤의 출석을 구독자에게 알린다.
        OnAttendanceChanged?.Invoke(_attendance);
        return true;
    }
}

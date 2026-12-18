using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// 업그레이드 기획 값 표(서버 우선, 실패하면 로컬 SO)로 다섯 종류의 업그레이드를 만들어 들고, 레벨 올리기와 파워 계산을 맡는 싱글톤 클래스.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    private const string LoginSceneName = "LoginScene";

    // 서버에서 받지 못했을 때 쓰는 로컬 기획 값 표.
    [SerializeField] private UpgradeSpecTableSO _specTable;

    // 서버에서 기획 값 표를 받는 주소.
    [SerializeField] private string _specTableUrl = "/tables/upgrade_spec";

    private Upgrade[] _upgrades;

    // 업그레이드 레벨을 저장하고 불러오는 저장소.
    private IUpgradeRepository _repository;

    // 서버에서 기획 값 표를 받아 오는 저장소. 만든 뒤에는 약속 타입으로만 든다.
    private IUpgradeSpecTableRepository _specTableRepository;

    // 레벨이 오를 때마다 오른 뒤의 업그레이드를 담아 호출되는 이벤트.
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    // 클릭 파워: (1 + 귤 간식) × (1 + 온천 힐링 / 100) × (1 + 황금 카피바라 / 100). 읽을 때마다 계산한다.
    public double ClickPower =>
        (1 + Get(UpgradeType.ClickFlat).Effect)
        * (1 + Get(UpgradeType.ClickPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    // 자동 파워: (1 + 오리 친구) × (1 + 카피바라 모자 / 100) × (1 + 황금 카피바라 / 100). 읽을 때마다 계산한다.
    public double AutoPower =>
        (1 + Get(UpgradeType.AutoFlat).Effect)
        * (1 + Get(UpgradeType.AutoPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    // 로컬 표와 저장된 레벨로 업그레이드를 먼저 만들고, 서버 표를 받아 오면 그것으로 다시 만든다.
    protected override async void Awake()
    {
        // 싱글톤 등록을 먼저 마친다.
        base.Awake();

        // 표가 연결되지 않았으면 시작할 수 없다.
        if (_specTable == null)
        {
            throw new InvalidOperationException("UpgradeSpecTableSO가 연결되지 않았습니다.");
        }

        bool checkAccount = AccountManager.Instance != null && AccountManager.Instance.IsLoggedIn;

        // 로그인하지 않고 바로 플레이했으면 경고를 남기고 로그인 씬을 연다.
        if (!checkAccount)
        {
            Debug.LogWarning($"로그인한 이메일이 없어 {LoginSceneName}을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);

            // 씬이 바뀌기 전 한 프레임 동안 화면이 읽을 수 있게 저장소 없이 레벨 0으로 만든다.
            _upgrades = CreateUpgrades(_specTable.Specs, null);
            return;
        }

        // Use Integrated Repository
        _repository = PlayerDataManager.Instance.UpgradeRepository;

        // create upgrade by local data for using when server request failed
        _upgrades = CreateUpgrades(_specTable.Specs, _repository);

        // create server repository -> if success then use this instead above
        _specTableRepository = new ServerUpgradeSpecTableRepository(_specTableUrl);
        await LoadServerSpecsAsync();
    }

    private async Task LoadServerSpecsAsync()
    {
        IReadOnlyList<UpgradeSpec> serverSpecs = await _specTableRepository.LoadSpecsAsync();
        // use local spec if cannot take
        if (serverSpecs == null || serverSpecs.Count == 0)
        {
            Debug.LogWarning("Use Local spec because failed to create upgrade spec from server table");
            return;
        }

        try
        {
            _upgrades = CreateUpgrades(serverSpecs, _repository);
        }
        catch (Exception e) when (e is InvalidOperationException || e is ArgumentException)
        {
            Debug.LogWarning($"failed to create upgrade by using server spec\n{e.Message}");
            return;
        }

        // for refresh upgrade ui
        foreach (Upgrade upgrade in _upgrades)
        {
            OnUpgradeChanged?.Invoke(upgrade);
        }
    }

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        // 해당 종류의 업그레이드를 읽기 전용으로 돌려준다.
        return _upgrades[(int)type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 해당 종류의 레벨을 올린다. 최대 레벨이면 알리지 않고 끝낸다.
        Upgrade upgrade = _upgrades[(int)type];
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 오른 종류의 레벨만 저장한다.
        _repository.SaveLevel(type, upgrade.Level);

        // 오른 뒤의 업그레이드를 구독자에게 알린다.
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }

    private static Upgrade[] CreateUpgrades(IReadOnlyList<UpgradeSpec> specs, IUpgradeRepository repository)
    {
        // 표의 줄마다 종류 칸에 저장된 레벨의 업그레이드를 넣으며 겹친 종류를 모은다.
        Upgrade[] upgrades = new Upgrade[Enum.GetValues(typeof(UpgradeType)).Length];
        List<string> duplicated = new List<string>();
        for (int i = 0; i < specs.Count; i++)
        {
            // 저장된 레벨(저장소가 없으면 0)을 0부터 최대 레벨 사이로 맞춰 업그레이드를 만든다.
            UpgradeSpec spec = specs[i];
            int savedLevel = repository != null ? repository.LoadLevel(spec.Type) : 0;
            int level = Math.Clamp(savedLevel, 0, spec.MaxLevel);
            Upgrade upgrade = new Upgrade(spec, level);
            int index = (int)upgrade.Type;
            if (upgrades[index] != null)
            {
                duplicated.Add(upgrade.Type.ToString());
                continue;
            }

            upgrades[index] = upgrade;
        }

        // 비어 있는 칸의 종류를 빠진 종류로 모은다.
        List<string> missing = new List<string>();
        for (int i = 0; i < upgrades.Length; i++)
        {
            if (upgrades[i] == null)
            {
                missing.Add(((UpgradeType)i).ToString());
            }
        }

        // 빠졌거나 겹친 종류가 있으면 무엇인지 적어 예외를 던진다.
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 표에는 다섯 종류가 한 번씩 있어야 합니다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
        }

        return upgrades;
    }
}

using Cysharp.Threading.Tasks;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private PlayerDataRepository _repository;
    public ICurrencyRepository CurrencyRepository => _repository ??= new PlayerDataRepository();
    public IUpgradeRepository UpgradeRepository => _repository ??= new PlayerDataRepository();

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        _repository = new PlayerDataRepository();
        await _repository.LoadAsync();
    }
}
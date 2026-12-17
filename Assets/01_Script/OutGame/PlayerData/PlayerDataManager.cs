using Cysharp.Threading.Tasks;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private ServerPlayerDataRepository _repository;
    public ICurrencyRepository CurrencyRepository => _repository ??=
        new ServerPlayerDataRepository(AccountManager.Instance.AccessToken);
    public IUpgradeRepository UpgradeRepository => _repository ??=
        new ServerPlayerDataRepository(AccountManager.Instance.AccessToken);

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        string token = AccountManager.Instance.AccessToken;
        ServerPlayerDataRepository repository = new ServerPlayerDataRepository(token);
        await _repository.LoadAsync();
        _repository = repository;
    }
}
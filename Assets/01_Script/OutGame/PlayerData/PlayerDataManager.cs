public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private PlayerDataRepository _repository;
    public ICurrencyRepository CurrencyRepository => _repository ??= new PlayerDataRepository();
    public IUpgradeRepository UpgradeRepository => _repository ??= new PlayerDataRepository();

    protected override void Awake()
    {
        base.Awake();
        _repository = new PlayerDataRepository();

        DontDestroyOnLoad(gameObject);
    }
}
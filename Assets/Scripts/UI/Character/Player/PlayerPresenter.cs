public class PlayerPresenter
{
    private Health _health;
    private RepositoryExperience _repositoryExperience;
    private RepositoryMoney _repositoryMoney;
    private IPlayerViewer _playerViewer;
    private Wave[] _waves;

    public PlayerPresenter(Health spiritHealth, RepositoryExperience repositoryExperience, RepositoryMoney repositoryMoney, IPlayerViewer spiritViewer, Wave[] waves)
    {
        _health = spiritHealth;
        _repositoryExperience = repositoryExperience;
        _repositoryMoney = repositoryMoney;
        _playerViewer = spiritViewer;
        _waves = waves;
    }

    public virtual void Enable()
    {
        _health.Hit += _playerViewer.ChangeHealthBarValue;

        _playerViewer.ChangeHealthBarValue(_health.CurrentValue / _health.MaxValue);

        _repositoryExperience.ExperienceCollected += _playerViewer.ChangeExperienceBarValue;

        _repositoryExperience.ExperienceFilled += _playerViewer.ChangeExperienceText;

        _repositoryMoney.MoneyCollected += _playerViewer.ChangeMoneyText;

        for (int i = 0; i < _waves.Length; i++)
        {
            _waves[i].WaveTextChanged += _playerViewer.ChangeWaveText;
        }
    }

    public virtual void Disable()
    {
        _health.Hit -= _playerViewer.ChangeHealthBarValue;

        _repositoryExperience.ExperienceCollected -= _playerViewer.ChangeExperienceBarValue;

        _repositoryExperience.ExperienceFilled -= _playerViewer.ChangeExperienceText;

        _repositoryMoney.MoneyCollected -= _playerViewer.ChangeMoneyText;

        for (int i = 0; i < _waves.Length; i++)
        {
            _waves[i].WaveTextChanged -= _playerViewer.ChangeWaveText;
        }
    }
}

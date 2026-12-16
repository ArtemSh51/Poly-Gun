public class PlayerPresenter
{
    private Health _health;
    private RepositoryExperience _repositoryExperience;
    private RepositoryMoney _repositoryMoney;
    private IPlayerViewer _spiritViewer;
    private Wave[] _waves;

    public PlayerPresenter(Health spiritHealth, RepositoryExperience repositoryExperience, RepositoryMoney repositoryMoney, IPlayerViewer spiritViewer, Wave[] waves)
    {
        _health = spiritHealth;
        _repositoryExperience = repositoryExperience;
        _repositoryMoney = repositoryMoney;
        _spiritViewer = spiritViewer;
        _waves = waves;
    }

    public RepositoryMoney RepositoryMoney => _repositoryMoney;

    public virtual void Enable()
    {
        _health.Hit += _spiritViewer.ChangeHealthBarValue;

        _spiritViewer.ChangeHealthBarValue(_health.CurrentValue / _health.MaxValue);

        _repositoryExperience.ExperienceCollected += _spiritViewer.ChangeExperienceBarValue;

        _repositoryExperience.ExperienceFilled += _spiritViewer.ChangeExperienceText;

        _repositoryMoney.MoneyCollected += _spiritViewer.ChangeMoneyText;

        for (int i = 0; i < _waves.Length; i++)
        {
            _waves[i].WaveTextChanged += _spiritViewer.ChangeWaveText;
        }
    }

    public virtual void Disable()
    {
        _health.Hit -= _spiritViewer.ChangeHealthBarValue;

        _repositoryExperience.ExperienceCollected -= _spiritViewer.ChangeExperienceBarValue;

        _repositoryExperience.ExperienceFilled -= _spiritViewer.ChangeExperienceText;

        _repositoryMoney.MoneyCollected -= _spiritViewer.ChangeMoneyText;

        for (int i = 0; i < _waves.Length; i++)
        {
            _waves[i].WaveTextChanged -= _spiritViewer.ChangeWaveText;
        }
    }
}

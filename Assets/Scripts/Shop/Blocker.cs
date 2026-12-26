using UnityEngine;
using UnityEngine.UI;

public class Blocker : ButtonController
{
    [SerializeField] private Toggle _toggle;

    [SerializeField] private RepositoryExperience _repositoryExperience;
    [SerializeField] private RepositoryMoney _repositoryMoney;

    [SerializeField] private int _experienceUnlock;
    [SerializeField] private int _moneyUnlock;

    public int ExperienceUnlock => _experienceUnlock;
    public int MoneyUnlock => _moneyUnlock;

    public override void Click()
    {
        if (_repositoryExperience.CurrentLevel >= _experienceUnlock && _repositoryMoney.CurrentValue >= _moneyUnlock)
        {
            _toggle.interactable = true;

            _repositoryMoney.Spend(_moneyUnlock);

            Destroy(gameObject);
        }
    }
}

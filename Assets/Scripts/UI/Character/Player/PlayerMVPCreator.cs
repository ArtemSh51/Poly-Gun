using UnityEngine;

public class PlayerMVPCreator : MonoBehaviour
{
    [SerializeField] private PlayerViewer _viewer;
    [SerializeField] private Health _health;
    [SerializeField] private RepositoryExperience _repositoryExperience;
    [SerializeField] private RepositoryMoney _repositoryMoney;
    [SerializeField] private Wave[] _waves;

    private PlayerPresenter _presenter;
    private IPlayerViewer _visible;

    public void Awake()
    {
        _visible = _viewer;

        if (_visible != null)
        {
            _presenter = new PlayerPresenter(_health, _repositoryExperience, _repositoryMoney, _visible, _waves);
        }
    }

    public void OnEnable()
    {
        _presenter.Enable();
    }

    public void OnDisable()
    {
        _presenter?.Disable();
    }
}

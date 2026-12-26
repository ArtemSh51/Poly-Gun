using UnityEngine;

public class MVPCreator : MonoBehaviour
{
    [SerializeField] private Viewer _viewer;
    [SerializeField] private Health _health;

    private Presenter _presenter;
    private IViewer _visible;

    public virtual void Awake()
    {
        _visible = _viewer;

        if (_visible != null)
        {
            _presenter = new Presenter(_health, _visible);
        }
    }

    public void OnEnable()
    {
        _presenter.Enable();
    }

    public void OnDisable()
    {
        _presenter.Disable();
    }
}

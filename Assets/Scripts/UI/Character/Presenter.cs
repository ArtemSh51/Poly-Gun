public class Presenter
{
    private Health _health;
    private IViewer _spiritViewer;

    public Presenter(Health spiritHealth, IViewer spiritViewer)
    {
        _health = spiritHealth;
        _spiritViewer = spiritViewer;
    }

    public IViewer GetViewer()
    {
        return _spiritViewer;
    }

    public virtual void Enable()
    {
        _health.Hit += _spiritViewer.ChangeHealthBarValue;

        _spiritViewer.ChangeHealthBarValue(_health.CurrentValue / _health.MaxValue);
    }

    public virtual void Disable()
    {
        _health.Hit -= _spiritViewer.ChangeHealthBarValue;
    }
}

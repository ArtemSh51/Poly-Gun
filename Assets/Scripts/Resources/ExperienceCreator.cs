using UnityEngine;

public class ExperienceCreator : Spawner<Experience>
{
    [SerializeField] private SpiritSpawner _spawner;
    [SerializeField] private Experience _prefab;
    [SerializeField] private Player _player;
    [SerializeField] private ExperienceToucher _toucher;

    private void OnEnable()
    {
        _spawner.SpiritReturned += Create;
        _toucher.Touched += Returned;
    }

    private void OnDisable()
    {
        _spawner.SpiritReturned -= Create;
        _toucher.Touched -= Returned;
    }

    protected override Experience CreateItem()
    {
        return Instantiate(_prefab);
    }

    private void Create(Vector3 position, int value)
    {
        Experience newExperience = _pool.Get();
        newExperience.SetPosition(position);
        newExperience.SetValue(value);
        newExperience.SetPlayer(_player);
    }

    private void Returned(Experience experience)
    {
        _pool.Release(experience);
    }
}

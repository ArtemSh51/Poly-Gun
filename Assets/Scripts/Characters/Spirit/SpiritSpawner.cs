using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiritSpawner : Spawner<Spirit>
{
    private const bool CanCreate = true;

    [SerializeField] private List<Spirit> _enemyPrefabs;
    [SerializeField] private float _minAngle = 0;
    [SerializeField] private float _maxAngle = 360;
    [SerializeField] private float _radius;
    [SerializeField] private Transform _area;
    [SerializeField] private Player _player;
    [SerializeField] private RepositoryMoney _repositoryMoney;

    private WaitForSeconds _wait;
    private List<float> _chancesOccurrence;
    private float _timeBeforeCreation;

    public event Action<Vector3, int> SpiritReturned;

    public int CountEnimies { get; private set; }
    public int CountCreatedEnimies { get; private set; }
    public int CurrentCountEnimies { get; private set; }

    private void Start()
    {
        StartCoroutine(CreateEnemies());
    }

    public void SetSpawn(int countEnemies, float timeBeforeCreation, List<float> chancesOccurrence)
    {
        if (chancesOccurrence == null)
            throw new Exception($"{nameof(chancesOccurrence)} не должен быть null");

        CountCreatedEnimies = 0;
        CurrentCountEnimies = countEnemies;
        CountEnimies = countEnemies;

        _timeBeforeCreation = timeBeforeCreation;
        _chancesOccurrence = chancesOccurrence;
        _wait = new WaitForSeconds(_timeBeforeCreation);
    }

    protected override Spirit CreateItem()
    {
        return Instantiate(SpiritFactory.Create(_enemyPrefabs, _chancesOccurrence));
    }

    protected override void OnGetItem(Spirit spirit)
    {
        base.OnGetItem(spirit);

        spirit.GetComponent<SpiritHealth>().Killed += ReturnEnemy;
    }

    protected override void OnReleaseItem(Spirit spirit)
    {
        base.OnReleaseItem(spirit);

        spirit.GetComponent<SpiritHealth>().Killed -= ReturnEnemy;
    }

    private void ReturnEnemy(Spirit spirit)
    {
        SpiritReturned?.Invoke(spirit.transform.position, spirit.GetComponent<ExperienceKeeper>().Value);

        _pool.Release(spirit);

        CurrentCountEnimies--;

        _repositoryMoney.Add(spirit.GetComponent<MoneyKeeper>().Value);
    }

    private IEnumerator CreateEnemies()
    {
        while (CanCreate)
        {
            if (CountCreatedEnimies < CountEnimies)
            {
                Spirit newEnemy = _pool.Get();

                SpiritMover spiritMover = newEnemy.GetComponent<SpiritMover>();
                spiritMover.SetPlayer(_player);

                float yPosition = _area.position.y + newEnemy.transform.localScale.y / 2;

                float randomValue = UnityEngine.Random.Range(_minAngle, _maxAngle);

                newEnemy.transform.position = new Vector3(Mathf.Sin(randomValue), yPosition, Mathf.Cos(randomValue)) * _radius;

                CountCreatedEnimies++;
                yield return _wait;
            }
            else
            {
                yield return null;
            }
        }
    }
}
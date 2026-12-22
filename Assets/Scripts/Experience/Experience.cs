using UnityEngine;
using System;

public class Experience : MonoBehaviour
{
    [SerializeField] private float _speed;

    private Player _player;

    public int CurrentValue { get; private set; }

    private void Update()
    {
        Vector3 direction = (_player.transform.position - transform.position).normalized;

        transform.Translate(direction * _speed * Time.deltaTime);
    }

    public void SetPlayer(Player player)
    {
        _player = player;
    }

    public void SetValue(int value)
    {
        if (value < 0)
        {
            throw new ArgumentException($"{nameof(value)} должен быть не меньше 0");
        }

        CurrentValue = value;
    }

    public void SetPosition(Vector3 position)
    {
        transform.position = position;
    }
}

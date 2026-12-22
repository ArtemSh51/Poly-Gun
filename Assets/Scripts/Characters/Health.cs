using System;
using UnityEngine;

public abstract class Health : MonoBehaviour
{
    [SerializeField] private float _currentValue;

    private float _maxValue;

    public event Action<float> Hit;

    public float MaxValue => _maxValue;

    public float CurrentValue => _currentValue;

    private void Awake()
    {
        _maxValue  = _currentValue;
    }

    public void TakeDamage(float amount)
    {
        _currentValue -= amount;

        _currentValue = Mathf.Clamp(_currentValue, 0, _maxValue);

        Hit?.Invoke(CurrentValue / MaxValue);

        if (_currentValue == 0)
        {
            Kill();
        }
    }

    public void SetFullHealth()
    {
        _currentValue = _maxValue;
    }

    public abstract void Kill();
}

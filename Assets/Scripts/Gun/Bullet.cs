using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _damage;
    [SerializeField] private float _lifetime;

    private Rigidbody _rigidbody;

    public event Action<Bullet> Killed;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        StartCoroutine(Kill());
    }

    public virtual void OnCollisionEnter(Collision collision) { }

    public Rigidbody GetRigidbody()
    {
        return _rigidbody;
    }

    public void Fly(Transform direction)
    {
        _rigidbody.AddForce(direction.forward * _speed, ForceMode.Impulse);
    }

    public float GetDamage()
    {
        return _damage;
    }

    private IEnumerator Kill()
    {
        yield return new WaitForSeconds(_lifetime);

        InvokeKilled();
    }

    public void InvokeKilled()
    {
        Killed?.Invoke(this);
    }
}

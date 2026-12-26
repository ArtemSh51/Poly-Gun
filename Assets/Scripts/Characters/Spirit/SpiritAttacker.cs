using System.Collections;
using UnityEngine;

public class SpiritAttacker : MonoBehaviour
{
    private bool CanAttack = true;

    [SerializeField] private float _timeBetweenAttacks;
    [SerializeField] private float _damage;
    [SerializeField] private float _distance;

    private Coroutine _coroutine;
    private Ray _ray;

    public void Attack()
    {
        _ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(_ray, out hit, _distance) && hit.transform.TryGetComponent(out PlayerHealth damageable))
        {
            if (_coroutine == null)
            {
                _coroutine = StartCoroutine(DealDamage(damageable));
            }
        }
        else
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);

                _coroutine = null;
            }
        }
    }

    private IEnumerator DealDamage(PlayerHealth playerHealth)
    {
        WaitForSeconds wait = new WaitForSeconds(_timeBetweenAttacks);

        while (CanAttack)
        {
            yield return wait;

            playerHealth.TakeDamage(_damage);
        }
    }
}

using UnityEngine;

public class RocketBullet : Bullet
{
    [SerializeField] private float _radius;
    [SerializeField] private int _countColliders;

    private Collider[] _colliders;

    public override void OnCollisionEnter(Collision collision)
    {
        _colliders = new Collider[_countColliders];

        int count = Physics.OverlapSphereNonAlloc(transform.position, _radius, _colliders);

        for(int i = 0; i < count; i++)
        {
            if (_colliders[i].TryGetComponent(out SpiritHealth spiritHealth))
            {
                spiritHealth.TakeDamage(GetDamage());
            }
        }

        InvokeKilled();
    }
}

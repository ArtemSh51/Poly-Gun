using UnityEngine;

public class RicochetedBullet : Bullet
{
    private Vector3 _oldRigidbody;

    public override void OnCollisionEnter(Collision collision)
    {
        _oldRigidbody = GetRigidbody().velocity;

        GetRigidbody().velocity = Vector3.Reflect(GetRigidbody().velocity, collision.contacts[0].normal).normalized * _oldRigidbody.magnitude;

        if (collision.collider.TryGetComponent(out SpiritHealth spiritHealth))
        {
            spiritHealth.TakeDamage(GetDamage());
        }
    }
}

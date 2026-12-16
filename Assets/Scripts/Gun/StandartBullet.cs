using UnityEngine;

public class StandartBullet : Bullet
{
    public override void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.TryGetComponent(out SpiritHealth spiritHealth))
        {
            spiritHealth.TakeDamage(GetDamage());
        }
    }
}

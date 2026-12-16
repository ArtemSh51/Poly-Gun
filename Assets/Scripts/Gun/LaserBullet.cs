using UnityEngine;

public class LaserBullet : Bullet
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out SpiritHealth spiritHealth))
        {
            spiritHealth.TakeDamage(GetDamage());
        }
    }
}

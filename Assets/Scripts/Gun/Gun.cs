using UnityEngine;

public class Gun : Spawner<Bullet>
{
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private Transform _muzzle;
    [SerializeField] private InputReader _inputReader;

    private void OnEnable()
    {
        _inputReader.Shooted += CreateBullet;
    }

    private void OnDisable()
    {
        _inputReader.Shooted -= CreateBullet;
    }

    protected override Bullet CreateItem()
    {
        return Instantiate(_bulletPrefab);
    }

    protected override void OnGetItem(Bullet bullet)
    {
        base.OnGetItem(bullet);

        bullet.Killed += ReturnBullet;
    }

    protected override void OnReleaseItem(Bullet bullet)
    {
        base.OnReleaseItem(bullet);

        bullet.Killed -= ReturnBullet;
    }

    private void CreateBullet()
    {
        Bullet newBullet = _pool.Get();
        newBullet.transform.position = _muzzle.position;
        newBullet.Fly(_muzzle);
    }

    private void ReturnBullet(Bullet bullet)
    {
        _pool.Release(bullet);
    }
}
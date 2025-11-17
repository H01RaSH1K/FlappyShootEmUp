using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private Transform _shootFrom;
    [SerializeField] private Pool<Bullet> _bulletPool;

    public void Shoot()
    {
        Bullet bullet = _bulletPool.GetObject(); 
        bullet.Initialize(_shootFrom.position, transform.rotation);
    }

    public void SetBulletPool(BulletPool bulletPool)
    {
        if (bulletPool != null)
            _bulletPool = bulletPool;
    }
}

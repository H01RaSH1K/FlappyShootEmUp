using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoubletEnemy : Enemy
{
    [SerializeField] private Gun _secondGun;
    [SerializeField] private float _shootingInterval;

    private WaitForSeconds _waitForShot;

    protected override void Awake()
    {
        base.Awake();
        _waitForShot = new WaitForSeconds(_shootingInterval);
    }

    protected override IEnumerator ShootingCoroutine()
    {
        while (enabled)
        {
            Gun.Shoot();
            _secondGun.Shoot();
            yield return _waitForShot;
        }

        _shootingCoroutine = null;
    }

    protected override void SetBulletPool(BulletPool bulletPool)
    {
        base.SetBulletPool(bulletPool);
        _secondGun.SetBulletPool(bulletPool);
    }
}

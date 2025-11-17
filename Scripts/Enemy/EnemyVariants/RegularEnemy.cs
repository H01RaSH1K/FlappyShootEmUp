using System.Collections;
using UnityEngine;

public class RegularEnemy : Enemy
{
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
            yield return _waitForShot;
        }

        _shootingCoroutine = null;
    }
}

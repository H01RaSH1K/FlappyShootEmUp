using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BurstEnemy : Enemy
{
    [SerializeField] private float _burstInterval;
    [SerializeField] private float _shootingInterval;
    [SerializeField] private int _shotsInBurst;

    private WaitForSeconds _waitForBurst;
    private WaitForSeconds _waitForShot;

    protected override void Awake()
    {
        base.Awake();
        _waitForBurst = new WaitForSeconds(_burstInterval);
        _waitForShot = new WaitForSeconds(_shootingInterval);
    }

    protected override IEnumerator ShootingCoroutine()
    {
        while (enabled)
        {
            int shotsMade = 0;
            
            while (shotsMade < _shotsInBurst)
            {
                Gun.Shoot();
                shotsMade++;
                yield return _waitForShot;
            }

            yield return _waitForBurst;
        }

        _shootingCoroutine = null;
    }
}

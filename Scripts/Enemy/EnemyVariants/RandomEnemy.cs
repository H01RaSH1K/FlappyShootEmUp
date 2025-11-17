using System.Collections;
using UnityEngine;

public class RandomEnemy : Enemy
{
    [SerializeField] private float _shootingIntervalMin;
    [SerializeField] private float _shootingIntervalMax;

    protected override IEnumerator ShootingCoroutine()
    {
        while (enabled)
        {
            Gun.Shoot();
            WaitForSeconds waitForSecond = new WaitForSeconds(Random.Range(_shootingIntervalMin, _shootingIntervalMax));
            yield return waitForSecond;
        }

        _shootingCoroutine = null;
    }
}

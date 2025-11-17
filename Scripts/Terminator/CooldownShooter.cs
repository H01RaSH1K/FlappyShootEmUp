using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CooldownShooter : MonoBehaviour
{
    [SerializeField] private Gun _gun;
    [SerializeField] private float _cooldown;

    private WaitForSeconds _waitForCooldown;
    private Coroutine _shootingCoroutine;

    private void Awake()
    {
        _waitForCooldown = new WaitForSeconds(_cooldown);
    }

    public void TryShoot()
    {
        if (_shootingCoroutine == null)
            _shootingCoroutine = StartCoroutine(ShootingCoroutine());
    }

    private IEnumerator ShootingCoroutine()
    {
        _gun.Shoot();
        yield return _waitForCooldown;
        _shootingCoroutine = null;
    }
}

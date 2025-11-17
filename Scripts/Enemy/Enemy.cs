using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Looker))]
[RequireComponent(typeof(Destructible))]
public abstract class Enemy : MonoBehaviour, IPoolObject<Enemy>
{
    private Looker _looker;
    private Destructible _destructible;

    protected Coroutine _shootingCoroutine;

    [SerializeField] protected Gun Gun;

    public event Action<Enemy> Expired;

    protected virtual void Awake()
    {
        _looker = GetComponent<Looker>();
        _destructible = GetComponent<Destructible>();
    }

    private void OnEnable()
    {
        _destructible.Destructed += OnDestructed;
    }

    private void OnDisable()
    {
        if (_shootingCoroutine != null)
        {
            StopCoroutine(_shootingCoroutine);
            _shootingCoroutine = null;
        }

        _destructible.Destructed -= OnDestructed;
    }

    public void StartShooting(Transform target, BulletPool bulletPool)
    {
        if (_shootingCoroutine != null)
        {
            StopCoroutine(_shootingCoroutine);
            _shootingCoroutine = null;
        }

        _looker.StartLooking(target);
        SetBulletPool(bulletPool);
        _shootingCoroutine = StartCoroutine(ShootingCoroutine());
    }

    protected abstract IEnumerator ShootingCoroutine();

    protected virtual void SetBulletPool(BulletPool bulletPool)
    {
        Gun.SetBulletPool(bulletPool);
    }

    private void OnDestructed(Destructible _)
    {
        Expired?.Invoke(this);
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

using Random = UnityEngine.Random;

public class PoolCollection<T> : Restartable where T : MonoBehaviour, IPoolObject<T>
{
    [SerializeField] private List<Pool<T>> _pools;

    public event Action<T> Releasing;

    private void OnEnable()
    {
        foreach (Pool<T> pool in _pools)
            pool.Releasing += OnRelease;
    }

    private void OnDisable()
    {
        foreach (Pool<T> pool in _pools)
            pool.Releasing -= OnRelease;
    }

    public T GetRandomObject()
    {
        if (_pools.Count == 0)
            return null;

        Pool<T> pool = GetRandomPool();
        return pool.GetObject();
    }

    public Pool<T> GetRandomPool()
    {
        if (_pools.Count == 0)
            return null;

        int poolIndex = Random.Range(0, _pools.Count);
        return _pools[poolIndex];
    }

    public override void Restart()
    {
        foreach (Pool<T> pool in _pools)
            pool.Restart();
    }

    private void OnRelease(T poolObject)
    {
        Releasing(poolObject);
    }
}

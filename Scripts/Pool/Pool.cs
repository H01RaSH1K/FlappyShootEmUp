using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Pool<T> : Restartable where T : MonoBehaviour, IPoolObject<T>
{
    [SerializeField] private T _objectPrefab;
    [SerializeField] private int _poolCapacity = 10;
    [SerializeField] private int _poolMaxSize = 50;

    private ObjectPool<T> _pool;
    private List<T> _activeObjects;

    public event Action<T> Releasing;

    protected virtual void Awake()
    {
        _pool = new ObjectPool<T>(
            createFunc: CreateObject,
            actionOnGet: OnGetObject,
            actionOnRelease: OnReleaseObject,
            actionOnDestroy: OnDestroyObject,
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize
        );

        _activeObjects = new List<T>();
    }

    public T GetObject()
    {
        return _pool.Get();
    }

    public override void Restart()
    {
        T[] objectsToRelease = _activeObjects.ToArray();

        foreach (T poolObject in objectsToRelease)
            _pool.Release(poolObject);
    }

    private void OnGetObject(T poolObject)
    {
        _activeObjects.Add(poolObject);
        poolObject.gameObject.SetActive(true);
    }

    protected virtual T CreateObject()
    {
        T poolObject = Instantiate(_objectPrefab);
        poolObject.Expired += OnObjectExpired;
        return poolObject;
    }

    private void OnDestroyObject(T poolObject)
    {
        poolObject.Expired -= OnObjectExpired;
        Destroy(poolObject);
    }

    private void OnObjectExpired(T poolObject)
    {
        _pool.Release(poolObject);
    }

    private void OnReleaseObject(T poolObject)
    {
        Releasing?.Invoke(poolObject);
        _activeObjects.Remove(poolObject);
        poolObject.gameObject.SetActive(false);
    }
}

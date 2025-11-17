using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : Restartable
{
    [SerializeField] private float _lowerSpawnLimit;
    [SerializeField] private float _upperSpawnLimit;
    [SerializeField] private float _spawnInterval;
    [SerializeField] private EnemyPoolCollection _enemyPoolCollection;
    [SerializeField] private BulletPool _bulletPool;
    [SerializeField] private Transform _terminator;

    private WaitForSeconds _waitForSpawn;
    private Coroutine _spawningCoroutine;

    private void Awake()
    {
        _waitForSpawn = new WaitForSeconds(_spawnInterval);
    }

    public override void Restart()
    {
        if (_spawningCoroutine != null)
            StopCoroutine(_spawningCoroutine);

        _spawningCoroutine = StartCoroutine(SpawningCoroutine());
    }

    private IEnumerator SpawningCoroutine()
    {
        while (enabled)
        {
            yield return _waitForSpawn;
            Spawn();
        }
    }

    private void Spawn()
    {
        float spawnPositionY = Random.Range(_lowerSpawnLimit, _upperSpawnLimit);
        Vector3 spawnPosition = new Vector3(transform.position.x, spawnPositionY, transform.position.z);

        Enemy enemy = _enemyPoolCollection.GetRandomObject();
        enemy.transform.position = spawnPosition;
        enemy.StartShooting(_terminator, _bulletPool);
    }
}

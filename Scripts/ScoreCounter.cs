using System;
using UnityEngine;

public class ScoreCounter : Restartable
{
    [SerializeField] private PoolCollection<Enemy> _enemyReleaser;
    [SerializeField] private int _pointsForBulletKill = 3;
    [SerializeField] private int _defaultPoints = 1;
    [SerializeField] private int _invalidPoints = 0;

    public int Count { get; private set; }

    public event Action<int> CountChanged;

    private void OnEnable()
    {
        _enemyReleaser.Releasing += OnEnemyReleased;
    }

    private void OnDisable()
    {
        _enemyReleaser.Releasing -= OnEnemyReleased;
    }

    private void OnEnemyReleased(Enemy enemy)
    {
        Count += GetReward(enemy);
        CountChanged?.Invoke(Count);
    }

    private int GetReward(Enemy enemy)
    {
        Destructible destructible;

        if (enemy.TryGetComponent(out destructible))
        {
            if (destructible.LastDestructor == null)
                return _invalidPoints;

            if (destructible.LastDestructor is Bullet)
                return _pointsForBulletKill;

            return _defaultPoints;
        }

        return _invalidPoints;
    }

    public override void Restart()
    {
        Count = 0;
        CountChanged?.Invoke(Count);
    }
}
